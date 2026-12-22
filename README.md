<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Custom Injector Mods

커스텀 주사기 모드 모음입니다. 지금은 **SJ-0 «Nocturne»(녹턴)** 하나가 들어 있습니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(1.2.0)](https://github.com/danyhappy564-cmyk/Custom-injector-mods/releases/tag/1.2.0)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/Custom-injector-mods/tree/refs/heads/4.1)에 있습니다.

# SJ-0 «Nocturne»

효과를 **게임 안 F12에서 직접 정하는 주사기**입니다. 게임에 원래 있는 주사기 전체의 지속 시간과 세기도 한 번에 조절할 수 있습니다.

## 구하는 법

플리마켓과 테라피스트(우호도 3단계)에서 팝니다. 레이드 안에서는 나오지 않습니다. 생김새는 SJ9 TGLabs와 같습니다.

## 설정 (F12): 녹턴 효과

효과마다 **사용 / 지속시간(초) / 강도**가 있습니다. 바꾸면 다음에 놓는 주사부터 적용됩니다. 끈 효과는 아이템 설명에서도 사라집니다.

| 효과 | 기본 | 뜻 |
|---|---|---|
| 체력 재생 | 켜짐 · 60초 · 1.5 | 1초에 회복하는 양, 온몸 |
| 스태미나 회복 속도 | 켜짐 · 300초 · 5 | 차오르는 속도 증가 |
| 최대 스태미나 | 켜짐 · 300초 · 50 | 최대치 증가 |
| 근력·지구력 숙련 | 켜짐 · 300초 · 25 | 두 기술이 잠시 오름 |
| 중량 한계 증가 | 꺼짐 · 300초 · 15 | 들 수 있는 무게 증가 |
| 받는 피해 감소 | 꺼짐 · 120초 · 0.15 | 0.15면 15% 덜 받음 |
| 출혈 전부 제거 | 켜짐 · 60초 | 바로 멎고 그동안 다시 나지 않음 |
| 부정 효과 제거 | 켜짐 | 타박상·중독 등을 한 번에 없앰 |
| 고통·떨림 제거 | 켜짐 · 200초 · 15 | 진통제와 같음. 강도는 약효가 끝난 뒤 통증이 돌아오는 데 걸리는 시간 |
| 부작용 · 허기와 탈수 가속 | 켜짐 · 420초 · 1.2 | 1분 뒤부터 |
| 부작용 · 지연 통증 | 켜짐 · 120초 · 300 | 강도는 통증이 올 때까지의 시간(초) |

## 설정 (F12): 기존 주사기 한꺼번에 조절

게임에 원래 있는 주사기와 다른 모드가 더한 주사기에 적용됩니다. 녹턴과 구급약·붕대에는 적용되지 않습니다.

| 항목 | 기본 | 뜻 |
|---|---|---|
| 기존 주사기 조정 사용 | 꺼짐 | 켜야 아래 값이 적용됨 |
| 긍정 효과 지속시간 배수 | 1 | 2면 좋은 효과가 두 배로 오래 감 |
| 부작용 지속시간 배수 | 1 | 0.5면 부작용이 절반만 감 |
| 효과 강도 배수 | 1 | 좋은 효과와 부작용 모두의 세기 |

`0. 일반`의 `플러그인 사용`을 끄면 모든 주사기가 원래 값으로 돌아갑니다.

## 서버 설정 (`config/config.jsonc`)

가격과 파는 곳을 정합니다. 바꾼 뒤 서버를 다시 켭니다.

| 항목 | 기본 | 뜻 |
|---|---|---|
| `HandbookPrice` | 145000 | 도감 가격 |
| `FleaPrice` | 0 | 플리 가격. 0이면 도감 가격. 도감 가격보다 낮게 적으면 도감 가격으로 팔림 |
| `AllowOnFlea` | true | 플리에서 사고팔기 |
| `SellAtTrader` | true | 상인이 팔기 |
| `TraderId` | 테라피스트 | 파는 상인. 파일 안에 번호 목록이 있음 |
| `TraderLoyaltyLevel` | 3 | 필요한 우호도 단계 |
| `TraderPrice` | 0 | 상인 가격. 0이면 도감 가격 |
| `TraderStockCount` | 3 | 재고. -1이면 무제한 |
| `UseTime` | 2 | 주사 놓는 시간(초) |

## 설치

`Nocturne-2.0.0.zip`을 SPT 폴더에 풉니다.

| 부분 | 위치 |
|---|---|
| 클라 | `BepInEx/plugins/Nocturne/` |
| 서버 | `SPT_Runtime/user/mods/Nocturne/` |

서버만 있으면 녹턴이 기본 효과로 동작하고, 클라만 있으면 기존 주사기 조절만 됩니다.

## 빌드

```
dotnet build server/Nocturne.Server.csproj -c Release
```

클라까지 함께 빌드되고 `release/Nocturne-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

MIT. [LICENSE](LICENSE) 참고.
