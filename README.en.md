<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Custom Injector Mods

A collection of custom injectors. It currently contains one: **SJ-0 «Nocturne»**.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (1.2.0)](https://github.com/danyhappy564-cmyk/Custom-injector-mods/releases/tag/1.2.0). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Custom-injector-mods/tree/refs/heads/4.1).

# SJ-0 «Nocturne»

An injector whose **effects you set yourself in the F12 menu**. It can also scale the duration and strength of every injector already in the game.

## How to get it

Sold on the flea market and by Therapist (loyalty level 3). It never spawns in raids. It looks like the SJ9 TGLabs.

## Settings (F12): Nocturne effects

Each effect has **enabled / duration (seconds) / strength**. Changes apply from the next injection. A disabled effect also disappears from the item description. The F12 entries are in Korean, in the order of this table.

| Effect | Default | Meaning |
|---|---|---|
| 체력 재생 (health regeneration) | on · 60 s · 1.5 | Health per second, whole body |
| 스태미나 회복 속도 (stamina recovery) | on · 300 s · 5 | Faster recovery |
| 최대 스태미나 (max stamina) | on · 300 s · 50 | Higher maximum |
| 근력·지구력 숙련 (strength and endurance) | on · 300 s · 25 | Raises both skills for a while |
| 중량 한계 증가 (weight limit) | off · 300 s · 15 | Carry more |
| 받는 피해 감소 (damage taken) | off · 120 s · 0.15 | 0.15 means 15% less |
| 출혈 전부 제거 (stop bleeding) | on · 60 s | Stops at once and prevents new bleeding meanwhile |
| 부정 효과 제거 (clear negative effects) | on | Removes contusion, intoxication and so on once |
| 고통·떨림 제거 (pain and tremor) | on · 200 s · 15 | Like a painkiller. Strength is how long the pain takes to return afterwards |
| 부작용 · 허기와 탈수 가속 (hunger and thirst) | on · 420 s · 1.2 | Starts after one minute |
| 부작용 · 지연 통증 (delayed pain) | on · 120 s · 300 | Strength is the time until the pain starts, in seconds |

## Settings (F12): all existing injectors

Applies to the injectors of the game and to injectors added by other mods. Nocturne, medkits and bandages are not affected.

| Setting | Default | Meaning |
|---|---|---|
| 기존 주사기 조정 사용 (enable) | off | Needed for the values below |
| 긍정 효과 지속시간 배수 (buff duration) | 1 | 2 makes good effects last twice as long |
| 부작용 지속시간 배수 (side effect duration) | 1 | 0.5 halves the side effects |
| 효과 강도 배수 (strength) | 1 | Strength of both good and bad effects |

Turn off `플러그인 사용` (enable plugin) in `0. 일반` to return every injector to its original values.

## Server settings (`config/config.jsonc`)

Prices and where it is sold. Restart the server after a change.

| Setting | Default | Meaning |
|---|---|---|
| `HandbookPrice` | 145000 | Handbook price |
| `FleaPrice` | 0 | Flea price. 0 uses the handbook price. A value below the handbook price sells at the handbook price |
| `AllowOnFlea` | true | Can be traded on the flea market |
| `SellAtTrader` | true | Sold by a trader |
| `TraderId` | Therapist | Which trader. The file lists the IDs |
| `TraderLoyaltyLevel` | 3 | Required loyalty level |
| `TraderPrice` | 0 | Trader price. 0 uses the handbook price |
| `TraderStockCount` | 3 | Stock. -1 is unlimited |
| `UseTime` | 2 | Injection time in seconds |

## Install

Extract `Nocturne-2.0.0.zip` into the SPT folder.

| Part | Location |
|---|---|
| Client | `BepInEx/plugins/Nocturne/` |
| Server | `SPT_Runtime/user/mods/Nocturne/` |

With the server part alone Nocturne works with its default effects. With the client part alone you can only scale the existing injectors.

## Build

```
dotnet build server/Nocturne.Server.csproj -c Release
```

Builds the client as well and creates `release/Nocturne-<version>.zip`. No game install needed.

## License

MIT. See [LICENSE](LICENSE).
