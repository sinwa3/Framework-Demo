# Framework-Demo

1차 프로젝트(Fish Tycoon) 범용 프레임워크(매니저, 풀, 이벤트, 테이블, UI, 씬, 사운드, 세이브)를 직접 눌러 보는 데모 프로젝트입니다.

## 여는 법

1. 클론: `git clone https://github.com/sinwa3/Framework-Demo.git`
2. Unity Hub에서 Add로 이 폴더를 고릅니다(Unity 2022.3.62f3). 처음 열 때 패키지를 받느라 몇 분 걸립니다
3. 메뉴 `Demo > 데모 만들기`를 누릅니다. URP 설정, Coin과 UpgradePopup 프리팹, 씬 3개(DemoScene, LoadingScene, SecondScene), Build Settings가 만들어지고 DemoScene이 열립니다
4. Play

## 버튼마다 보여 주는 것

| 버튼 | 프레임워크 기능 | 볼 코드 |
|---|---|---|
| 팝업 열기 | `Managers.UI.OpenPopup<UpgradePopup>()`, 이름 바인딩, 테이블 한 줄 | `Demo/UpgradePopup.cs`, 프리팹 `Resources/Prefab/UI/PopupUI/UpgradePopup` |
| 토스트 | `Managers.UI.OpenToastMessage` | `Demo/DemoHUD.cs` |
| 테이블 읽기 | `Managers.Table.Upgrade.Map` | `Demo/UpgradeTable.cs`, `Resources/Table/UpgradeTable.csv`, `TableManager.cs`에 더한 두 곳 |
| 코인 (풀) | `Managers.Pool.Get`, `LifetimePoolObj` | Play 중 Hierarchy의 Pools |
| 골드 +100 | `Managers.Data.AddGold`, `OnGoldChanged` 이벤트로 숫자 갱신, `Managers.Sound.PlaySfx` | `Demo/DemoHUD.cs` |
| 씬 전환 | `Managers.Scene.LoadSceneWithLoading`, 로딩 씬 클릭 대기, 골드가 남아 있는 것 | `Demo/SecondScene.cs`, `SecondHUD.cs` |

팝업에서 골드가 모자라면 토스트가 뜹니다. 골드 +100을 눌러 모은 뒤 사면 됩니다.

## 원본에서 바꾼 곳

- `Scene/BaseScene.cs`의 `SceneType`에 `DemoScene`, `SecondScene` 추가
- `Manager/Core/TableManager.cs`에 `Upgrade` 프로퍼티와 로드 목록 한 항목 추가
- 이름의 `@` 접두어를 뺐습니다. 폴더는 `Assets/Scripts`, `Assets/Resources`, 실행 중 생기는 오브젝트는 `Managers`
- 데모 코드는 `Assets/Scripts/Demo/`, 나머지는 프레임워크 원본 그대로입니다(장르 부분만 뺌)
