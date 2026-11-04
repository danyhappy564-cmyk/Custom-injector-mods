<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

# Custom Injector Mods

A collection of custom injector mods for SPT. Currently includes only **SJ-0 «Nocturne»**.

---

# SJ-0 «Nocturne»

A custom injector for SPT 4.1.5. **Adjust all effects in-game through the BepInEx Configuration Manager (F12)**, and **tune the values of all existing injectors at once** as well.

> An unreleased prototype from TerraGroup Labs. If the SJ series traded stability for a single sharp edge, SJ-0 tries to sharpen every edge at once. The bill comes later.

## What's included

| | Location | Settings |
|---|---|---|
| **Server mod** | `user\mods\Nocturne` | `config\config.jsonc` — prices and vendors |
| **Client plugin** | `BepInEx\plugins\Nocturne` | **F12** — all effects (Korean) |

- **Model**: reuses SJ9 TGLabs' **black injector**. The bundle is already in the game, so **there is no bundle file to distribute**.
- **Cannot be looted**: not added to loot tables, bot inventories, or container pools. `RarityPvE` is also set to `Not_exist`, so it never appears in raids.
- **Acquisition**: flea market and a trader (Therapist LL3 by default). Both can be toggled in the config.

## F12 — SJ-0 «녹턴» (Nocturne) effects

Each effect has **사용 (Enabled), 지속시간(초) (Duration, seconds), and 강도 (Strength)** settings. Changes apply when you release the slider, **starting with the next injection**.

| Effect | Default | Description |
|---|---|---|
| 체력 재생 (Health regeneration) | On · 60 seconds · 1.5 | Health restored per second, across the body |
| 스태미나 회복 속도 (Stamina recovery rate) | On · 300 seconds · 5 | Added recovery rate |
| 최대 스태미나 (Maximum stamina) | On · 300 seconds · 50 | Added maximum |
| 근력·지구력 숙련 (Strength/Endurance skill gain) | On · 300 seconds · 25 | Experience gain for both skills |
| 중량 한계 증가 (Increased weight limit) | **Off** · 300 seconds · 15 | Off by default because of its balance impact |
| 받는 피해 감소 (Incoming damage reduction) | **Off** · 120 seconds · 0.15 | 0.15 means 15% reduction; off by default |
| 출혈 전부 제거 (Remove all bleeding) | On · 60 seconds | Removes bleeding immediately and prevents recurrence for the duration |
| 부정 효과 제거 (Remove negative effects) | On | Immediately removes non-bleeding debuffs such as contusions and poisoning; one-time, no duration |
| 고통·떨림 제거 (Remove pain/tremor) | On · 200 seconds · 15 | Works like painkillers and removes hand tremor too. Strength = time in seconds for pain to gradually return after the effect ends |
| 부작용 · 허기와 탈수 가속 (Side effect: faster hunger/dehydration) | On · 420 seconds · 1.2 | Starts after one minute; for balance |
| 부작용 · 지연 통증 (Side effect: delayed pain) | On · 120 seconds · 300 | Strength = delay before pain, in seconds |

**Disabled effects are removed entirely.** Rather than setting duration to 0, their rows are removed from the buff list, so the game does not process them and item tooltips do not show them.

Disabling `0. 일반 → 플러그인 사용` (0. General → Enable plugin) **immediately restores the server's original values** for both Nocturne and all existing injectors. Recalculation always starts from the original baseline, preventing accumulated or stuck values.

## F12 — Batch adjustment of existing injectors

Applies multipliers to **all** vanilla injectors (SJ1/6/9/12, Propital, Zagustin, Adrenaline, eTG-c, etc.). Nocturne is excluded. There are just three multipliers to keep things simple.

| Setting | Range | Description |
|---|---|---|
| 기존 주사기 조정 사용 (Enable existing-injector adjustment) | on/off | Off by default |
| 긍정 효과 지속시간 배수 (Positive effect duration multiplier) | 0.1 ~ 5 | 2 makes beneficial effects last twice as long |
| 부작용 지속시간 배수 (Side effect duration multiplier) | 0.1 ~ 5 | 0.5 halves side effect durations |
| 효과 강도 배수 (Effect strength multiplier) | 0.1 ~ 5 | Scales both positive and negative effects |

Positive/negative classification uses **the game's own check** (`BuffType.IsBuff(Value)`), rather than a custom classification.

### Two sources of adjustable effects

Injector inspection entries come from **two distinct sources**:

| Inspection entry | Source |
| --- | --- |
| Health skill, hand tremor, health regeneration, energy/hydration recovery, etc. | **Stim buff table** in `globals` |
| **Pain removal, contusion treatment, bleeding prevention** | Item template **`effects_damage`** |
| Some energy/hydration effects | Item template **`effects_health`** |

The multipliers cover **all three**. For example, Propital's `고통 제거 240초` (Pain removal: 240 seconds) is in `effects_damage` and follows the positive effect duration multiplier.

All `effects_damage` entries prevent or remove debuffs (pain, contusions, bleeding), so they are **always classified as positive**. `effects_health` classification uses the value's sign.

Only items with **`StimulatorTemplate`** are targeted. Medkits, bandages, and splints also belong to the `MedsTemplate` family, but silently changing Salewa's pain relief duration would exceed the promised scope of “batch adjustment of existing **injectors**”, so they are excluded. Modded injectors are included automatically because the client selects template classes by item category.

## Server settings (`config/config.jsonc`)

Controls only prices and vendors. All effects are handled through F12. Changes require a **server restart**.

| Key | Default | Description |
|---|---|---|
| `HandbookPrice` | 145000 | Handbook price |
| `FleaPrice` | 0 | Flea price; 0 uses the handbook price |
| `AllowOnFlea` | true | Allows flea listings and purchases |
| `SellAtTrader` | true | Trader sales; the only source if the flea market is disabled |
| `TraderId` | Therapist | Trader ID (IDs for seven traders are commented in the file) |
| `TraderLoyaltyLevel` | 3 | Loyalty level 1~4 |
| `TraderPrice` | 0 | Trader selling price; 0 uses the handbook price |
| `TraderStockCount` | 3 | Stock; -1 means unlimited |
| `UseTime` | 2 | Injection animation time in seconds |

> SPT creates flea offers from the **price table** (`templates/prices`), not the handbook. `FleaPrice` is therefore the price actually paid; the server mod sets both.

## Load order (important)

The server mod has two stages because they cannot be combined.

| Stage | Slot | Purpose |
|---|---|---|
| `NocturneMod` | `Preload` (100000) | Item registration, buff seeds, handbook, flea prices, locales |
| `NocturneTraderOffer` | `TraderRegistration + 50` (300050) | Trader offers |

SPT 4.1's `DatabaseIntegrityService` **snapshots `TemplateTable.Items` when the profile loads**. Any items added afterward **terminate the server** with `DatabaseModifiedAfterCutoffException`. Only slots below 200000 precede that snapshot, so item registration must use `Preload`. This is also appropriate for handbook entries, which should exist before `HandbookCallbacks` processes them.

Traders, however, are only ready at `TraderRegistration`. Adding offers in `Preload` writes to an unpopulated table, **silently failing and leaving the item unavailable to buy**. Offers were therefore moved later. Late offers are safe: assortments are read per request, and flea trader offers are generated much later at `RagfairCallbacks` (900000).

## Why no restart is needed

Injector buffs come from a table in `globals`, which the client **copies at the moment of injection**:

```csharp
// EFT.HealthSystem.EffectsSettings.StimulatorSettings
public StimulatorBuffSettings GetPersonalBuffSettings(string buffName, int index, ...)
{
    StimulatorBuffSettings s = (StimulatorBuffSettings)Buffs[buffName][index].Clone();
    ...
}
```

There is no caching. When the plugin directly updates `Singleton<GlobalConfiguration>.Instance.Health.Effects.Stimulator.Buffs`, the next injection immediately uses those values. **Inspection tooltips read the same table, so displayed and actual effects always match**.

`effects_damage` / `effects_health` are live for the same reason: `HealthEffectsComponent`, used when applying them, **delegates directly** rather than copying the template:

```csharp
// EFT.InventoryLogic.HealthEffectsComponent
public Dictionary<EDamageEffectType, DamageEffectSpecification> DamageEffects => _template.DamageEffects;
```

**There are no Harmony patches.** `GlobalConfiguration`, `EffectsSettings`, and `StimulatorBuffSettings` are all public in 4.1's deobfuscated assembly, requiring neither a publicized build nor `spt-reflection`, and leaving nothing to rebind after game updates.

## Installation

1. `Nocturne.dll` + `config/` → `SPT_Runtime\user\mods\Nocturne\`
2. `Nocturne.Client.dll` → `BepInEx\plugins\Nocturne\`

Neither component requires the other. Server-only uses the defaults above; client-only can adjust existing injectors (with no Nocturne item, it logs one line and skips that part).

## Building

```
dotnet build Nocturne.slnx -c Release
```

The default `SptRoot` in `Directory.Build.props` is `E:\SPT 4.1`. For other paths, create `local.props` (gitignored) or pass `-p:SptRoot="D:\내경로"` (your path).

Successful builds automatically deploy to `SPT_Runtime\user\mods\Nocturne\` (config copied only the first time; existing files are never overwritten) and `BepInEx\plugins\Nocturne\`. Use `-p:SkipDeploy=true` when building with the server/game running. Deployment runs only on Windows; force it with `-p:OS=Windows_NT`.

## Verification

- Client plugin: compiled against the **actual 4.1.5 `Assembly-CSharp.dll`**, with zero warnings. Without reflection, compilation verifies binding; the built DLL was also decompiled to confirm use of the `Singleton<GlobalConfiguration>` path and `IsBuff`.
- **All 66 harness checks passed**:
  - **Execution slots of both IOnLoad implementations**: item registration in `Preload` (below 200000), trader offers after `TraderRegistration`. This regression check covers a bug that actually terminated the server.
  - All 11 `BuffType` strings used by the 11 effects exist in the real `EStimulatorBuffType` enum (checked by reflection against the 4.1.5 game assembly; one typo silently removes an effect).
  - Incoming damage reduction is negative; hunger/dehydration side effects are always negative.
  - Slider values reach buff rows unchanged; delayed pain strength maps to `Delay`.
  - The SJ9 clone inherits its model while **original SJ9 remains untouched**.
  - Handbook, flea price table, separate English/Korean locales, trader offers, and loyalty levels.
  - Duplicate registration with the same ID is rejected without creating duplicates.
- Deployment: in a replica `SPT_Runtime` + root `BepInEx` layout, both DLLs and config reached their intended locations, and edited configs were not overwritten.

## License

MIT.
