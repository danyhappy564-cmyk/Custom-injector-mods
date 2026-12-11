using System;
using System.Collections.Generic;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using JsonType;
using Settings = EFT.HealthSystem.EffectsSettings.StimulatorSettings.StimulatorBuffSettings;
using BuffTable = Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<EFT.HealthSystem.EffectsSettings.StimulatorSettings.StimulatorBuffSettings>>;

namespace Nocturne.Client;

/// <summary>
/// Writes the F12 values straight into the game's stimulator buff table.
///
/// This works because nothing caches the numbers: injecting a stim runs
/// <c>StimulatorSettings.GetPersonalBuffSettings</c>, which does
/// <c>Buffs[buffName][index].Clone()</c> at that moment. Editing the table therefore changes the
/// next injection - and the item's inspect tooltip, which reads the same table - with no restart.
/// </summary>
internal sealed class StimTuner
{
    /// <summary>A vanilla buff row plus the numbers it had before this plugin touched it.</summary>
    private sealed class VanillaRow
    {
        internal Settings Target = null!;
        internal float BaseDuration;
        internal float BaseValue;

        /// <summary>
        /// Captured up front: the game's own buff/debuff verdict (<c>BuffType.IsBuff(Value)</c>)
        /// depends on Value, and we scale Value, so reading it later would flip on its own.
        /// </summary>
        internal bool IsBuff;
    }

    /// <summary>
    /// One entry of a stimulant's <c>effects_damage</c> / <c>effects_health</c>, plus the numbers it
    /// had before this plugin touched it.
    /// <para>
    /// These are the rows the inspect window labels 고통 제거 / 타박상 치료 / 출혈 차단 and so on.
    /// They do NOT come from the stimulator buff table - they live on the item template, reached at
    /// use time through <c>HealthEffectsComponent</c>, which delegates rather than copying
    /// (<c>DamageEffects =&gt; _template.DamageEffects</c>). So editing the template is seen live by
    /// both the effect itself and the tooltip, exactly like the buff table.
    /// </para>
    /// </summary>
    private sealed class EffectRow
    {
        internal Action<float> SetDuration = null!;
        internal float BaseDuration;

        /// <summary>Health effects carry a magnitude; damage effects are duration-only.</summary>
        internal Action<float>? SetValue;
        internal float BaseValue;

        /// <summary>Captured up front, for the same reason the buff rows capture it.</summary>
        internal bool IsBuff;
    }

    private readonly ManualLogSource _log;
    private readonly NocturneSettings _settings;

    private readonly List<VanillaRow> _vanilla = new();
    private readonly Dictionary<string, EStimulatorBuffType> _buffTypes = new();
    private readonly Dictionary<string, EDamageEffectType> _damageTypes = new();

    private readonly List<EffectRow> _effects = new();

    /// <summary>Buff table keys that belong to an injector other than Nocturne.</summary>
    private readonly HashSet<string> _stimKeys = new();

    /// <summary>Nocturne's own template, if the server mod registered it. Tuned, never scaled.

    private StimulatorTemplate? _nocturne;
    
    private BuffTable? _bound;
    private ItemTemplates? _boundTemplates;
    private bool _dirty;
    private bool _warnedMissingKey;

    internal StimTuner(ManualLogSource log, NocturneSettings settings)
    {
        _log = log;
        _settings = settings;
    }

    /// <summary>Ask for a re-apply on the next tick. Cheap and safe to call repeatedly.</summary>
    internal void MarkDirty() => _dirty = true;

    internal void Tick()
    {
        if (!Singleton<GlobalConfiguration>.Instantiated)
        {
            // Back at the menu between profiles: forget the binding so the next config gets a
            // fresh baseline instead of one taken from a table that no longer exists.
            _bound = null;
            _boundTemplates = null;
            _nocturne = null;
            return;
        }

        var buffs = Singleton<GlobalConfiguration>.Instance?.Health?.Effects?.Stimulator?.Buffs;
        if (buffs == null || buffs.Count == 0)
        {
            return;
        }

        // Stimulant templates arrive with the item factory, on its own schedule, so they are bound
        // separately from the buff table.
        var templates = Singleton<ItemFactory>.Instantiated
            ? Singleton<ItemFactory>.Instance?.ItemTemplates
            : null;
        if (templates != null && templates.Count > 0 && !Il2.Same(templates, _boundTemplates))
        {
            CaptureEffects(templates);
            _boundTemplates = templates;
            _bound = null;
            _dirty = true;
        }

        // The table also holds food, drink, gas, frostbite and melee wound rows. Which ones belong to
        // an injector is only known from the templates, so the rows are captured after them.
        if (_boundTemplates != null && !Il2.Same(buffs, _bound))
        {
            RestoreVanilla();
            CaptureVanilla(buffs);
            _bound = buffs;
            _dirty = true;
        }

        if (!_dirty)
        {
            return;
        }

        Apply(buffs);
        _dirty = false;
    }

    /// <summary>
    /// Snapshots the duration and value of every buff row an injector uses. Nocturne's own rows are
    /// skipped because the plugin rebuilds those from scratch rather than scaling them.
    /// </summary>
    private void CaptureVanilla(BuffTable buffs)
    {
        _vanilla.Clear();
        var keys = 0;

        foreach (var pair in buffs)
        {
            if (pair.Value == null || !_stimKeys.Contains(pair.Key))
            {
                continue;
            }

            keys++;

            foreach (var row in pair.Value)
            {
                if (row == null)
                {
                    continue;
                }

                _vanilla.Add(new VanillaRow
                {
                    Target = row,
                    BaseDuration = row.Duration,
                    BaseValue = row.Value,
                    IsBuff = row.IsBuff,
                });
            }
        }

        _log.LogInfo($"Captured {_vanilla.Count} vanilla stimulator buff row(s) across {keys} stim(s).");
    }

    /// <summary>Puts captured rows back before a new capture, so our own values never become the baseline.</summary>
    private void RestoreVanilla()
    {
        foreach (var row in _vanilla)
        {
            row.Target.Duration = row.BaseDuration;
            row.Target.Value = row.BaseValue;
        }
    }

    /// <summary>
    /// Snapshots the duration (and, for health effects, the magnitude) of every damage/health effect
    /// on every stimulant template.
    /// <para>
    /// Scoped to <see cref="StimulatorTemplate"/> on purpose: MedsTemplate also covers medkits,
    /// bandages and splints, and quietly changing how long a Salewa suppresses pain is not what
    /// "기존 주사기 일괄 조정" says on the tin. Modded stims are picked up automatically, because the
    /// client chooses the template class from the item's category.
    /// </para>
    /// </summary>
    private void CaptureEffects(ItemTemplates templates)
    {
        _effects.Clear();
        _stimKeys.Clear();
        _nocturne = null;

        var stims = 0;
        foreach (var template in templates.Values)
        {
            if (!Il2.Is(template, out StimulatorTemplate stim))
            {
                continue;
            }

            // Nocturne is the one stim whose rows are rebuilt from the F12 values rather than
            // scaled from a baseline, so it stays out of this pool - which is what
            // "기존 주사기 일괄 조정" promises anyway. Matching on the buff key rather than the
            // item id keeps this tied to the mod's own marker.
            if (stim.StimulatorBuffs == NocturneBuffs.BuffsKey)
            {
                _nocturne = stim;
                continue;
            }

            stims++;
            if (!string.IsNullOrEmpty(stim.StimulatorBuffs))
            {
                _stimKeys.Add(stim.StimulatorBuffs);
            }
            
            if (stim.DamageEffects != null)
            {
                foreach (var effect in stim.DamageEffects.Values)
                {
                    if (effect == null)
                    {
                        continue;
                    }

                    var spec = effect;
                    _effects.Add(new EffectRow
                    {
                        SetDuration = v => spec.Duration = v,
                        BaseDuration = spec.Duration,
                        // Every damage effect on a stim removes or holds off a debuff - pain,
                        // contusion, bleeding - so they are all on the good side of the ledger.
                        IsBuff = true,
                    });
                }
            }

            if (stim.HealthEffects != null)
            {
                foreach (var effect in stim.HealthEffects.Values)
                {
                    if (effect == null)
                    {
                        continue;
                    }

                    var spec = effect;
                    _effects.Add(new EffectRow
                    {
                        SetDuration = v => spec.Duration = v,
                        BaseDuration = spec.Duration,
                        SetValue = v => spec.Value = v,
                        BaseValue = spec.Value,
                        // Energy/hydration on a stim can go either way; the sign decides.
                        IsBuff = spec.Value >= 0f,
                    });
                }
            }
        }

        _log.LogInfo(
            $"Captured {_effects.Count} damage/health effect row(s) across {stims} vanilla stimulant template(s)"
            + (_nocturne == null ? "." : "; SJ-0 «Nocturne» found and tuned separately."));
    }

    private void Apply(BuffTable buffs)
    {
        var on = _settings.Enabled.Value;

        ApplyNocturne(buffs, on);
        ApplyNocturneDamageEffects(on);
        ApplyVanilla(on);

        if (_settings.VerboseLogging.Value)
        {
            _log.LogInfo(on
                ? $"Applied settings ({_vanilla.Count} buff row(s) and {_effects.Count} damage/health effect row(s) rescaled)."
                : "Disabled - every stimulator is back to the values the server sent.");
        }
    }

    /// <summary>
    /// Rebuilds Nocturne's row array from the F12 values. Rebuilding rather than editing is what
    /// makes "효과 · 사용" an actual on/off: a disabled effect contributes no rows at all, so the
    /// game never rolls it and the tooltip never lists it.
    /// </summary>
    private void ApplyNocturne(BuffTable buffs, bool on)
    {
        if (!buffs.ContainsKey(NocturneBuffs.BuffsKey))
        {
            if (!_warnedMissingKey)
            {
                _warnedMissingKey = true;
                _log.LogInfo(
                    $"No '{NocturneBuffs.BuffsKey}' entry in the buff table - the Nocturne server mod is not "
                    + "installed, so only the vanilla stim settings below do anything.");
            }

            return;
        }

        var rows = new List<Settings>();

        foreach (var binding in _settings.Effects)
        {
            // When the plugin is switched off, fall back to each effect's shipped defaults, which
            // are exactly what the server wrote at boot.
            var enabled = on ? binding.Enabled : binding.Spec.DefaultEnabled;
            if (!enabled)
            {
                continue;
            }

            var duration = on ? binding.Duration : binding.Spec.DefaultDuration;
            var strength = on ? binding.Strength : binding.Spec.DefaultStrength;

            foreach (var buff in binding.Spec.Build(duration, strength))
            {
                if (!TryBuffType(buff.BuffType, out var buffType))
                {
                    continue;
                }

                rows.Add(new Settings
                {
                    BuffType = buffType,
                    SkillName = buff.SkillName,
                    AbsoluteValue = buff.AbsoluteValue,
                    Chance = (float)buff.Chance,
                    Delay = (float)buff.Delay,
                    Duration = (float)buff.Duration,
                    Value = (float)buff.Value,
                });
            }
        }

        // Swapped in one assignment: an injection that reads Length and then indexes must never see
        // a half-built array.
        buffs[NocturneBuffs.BuffsKey] = new Il2CppReferenceArray<Settings>(rows.ToArray());
    }

    /// <summary>
        /// Rebuilds Nocturne's own <c>effects_damage</c> table from the F12 values - the 고통 제거 row
    /// that behaves exactly like a painkiller's.
    /// <para>
    /// This has to be a template row rather than a buff-table row: the stimulator table can apply
    /// pain (<c>EStimulatorBuffType.Pain</c>) but has nothing that reliably takes it away, which is
    /// why the old 부정 효과 제거 entry did nothing you could feel. The dictionary is rebuilt rather
    /// than edited for the same reason the buff array is - a disabled effect has to leave no row at
    /// all, or the inspect window keeps advertising it.
    /// </para>
    /// </summary>
    private void ApplyNocturneDamageEffects(bool on)
    {
        if (_nocturne == null)
        {
            return;
        }

        var rows = new Il2CppSystem.Collections.Generic.Dictionary<EDamageEffectType, DamageEffectSpecification>();

        foreach (var binding in _settings.Effects)
        {
            var enabled = on ? binding.Enabled : binding.Spec.DefaultEnabled;
            if (!enabled)
            {
                continue;
            }

            var duration = on ? binding.Duration : binding.Spec.DefaultDuration;
            var strength = on ? binding.Strength : binding.Spec.DefaultStrength;

            foreach (var effect in binding.Spec.BuildDamage(duration, strength))
            {
                if (!TryDamageEffectType(effect.EffectType, out var type))
                {
                    continue;
                }

                rows[type] = new DamageEffectSpecification
                {
                    Delay = (float)effect.Delay,
                    Duration = (float)effect.Duration,
                    FadeOut = (float)effect.FadeOut,
                    Cost = 0,
                    HealthPenaltyMin = 0,
                    HealthPenaltyMax = 0,
                };
            }
        }

        // Swapped in one assignment, for the same reason the buff array is: using the syringe reads
        // this dictionary straight off the template and must never catch it half-built.
        _nocturne.DamageEffects = rows;
    }

    /// <summary>
    /// Rescales every vanilla row from its captured baseline. Always computing from the baseline
    /// rather than the current value is what keeps sliding back to 1.0 (or unticking the section)
    /// restore the original numbers exactly, and what stops repeated applies from compounding.
    /// </summary>
    private void ApplyVanilla(bool on)
    {
        var tune = on && _settings.TuneVanilla.Value;

        var buffDuration = tune ? _settings.VanillaBuffDuration.Value : 1f;
        var debuffDuration = tune ? _settings.VanillaDebuffDuration.Value : 1f;
        var strength = tune ? _settings.VanillaStrength.Value : 1f;

        foreach (var row in _vanilla)
        {
            row.Target.Duration = row.BaseDuration * (row.IsBuff ? buffDuration : debuffDuration);
            row.Target.Value = row.BaseValue * strength;
        }

        // The template-side effects - 고통 제거, 타박상 치료, 출혈 차단 and the energy/hydration
        // drains - ride the same multipliers. They were untouched until now, which is why those two
        // rows in particular never moved.
        foreach (var row in _effects)
        {
            row.SetDuration(row.BaseDuration * (row.IsBuff ? buffDuration : debuffDuration));
            row.SetValue?.Invoke(row.BaseValue * strength);
        }
    }

    private bool TryBuffType(string name, out EStimulatorBuffType buffType)
    {
        if (_buffTypes.TryGetValue(name, out buffType))
        {
            return true;
        }

        try
        {
            buffType = (EStimulatorBuffType)Enum.Parse(typeof(EStimulatorBuffType), name);
            _buffTypes[name] = buffType;
            return true;
        }
        catch (Exception)
        {
            // A game update that renamed a buff type should cost that one effect, not the mod.
            _log.LogWarning($"Unknown stimulator buff type '{name}' - skipping that effect.");
            buffType = default;
            return false;
        }
    }

    private bool TryDamageEffectType(string name, out EDamageEffectType effectType)
    {
        if (_damageTypes.TryGetValue(name, out effectType))
        {
            return true;
        }

        try
        {
            effectType = (EDamageEffectType)Enum.Parse(typeof(EDamageEffectType), name);
            _damageTypes[name] = effectType;
            return true;
        }
        catch (Exception)
        {
            _log.LogWarning($"Unknown damage effect type '{name}' - skipping that effect.");
            effectType = default;
            return false;
        }
    }
}
