# KonosubaRPG

Unity 6 (6000.5.x) / URP 2D 로 만드는 코노스바 팬 RPG.

## 씬 흐름

`00_Boot` → `01_Title` → 게임 시작 및 로딩 → `02_Home` (오프닝 스토리) → `03_Guild` (스토리 버튼, 에피소드 선택) → `04_Battle` (에피소드 스토리, 전투) → 길드 복귀

일반 씬 이동은 `SceneLoader.Instance.LoadScene(SceneNames.XXX)`로 로딩 화면과 BGM을 처리한다.

## 스크립트 구조 (`Assets/Scripts`)

| 폴더 | 내용 |
|---|---|
| `Core` | `Singleton<T>` 베이스, `SceneNames`(씬 이름 상수), `SaveKeys`(PlayerPrefs 키) |
| `Managers` | Boot 씬에서 만들어져 유지되는 매니저 (Audio, UI, Save, SceneLoader, Game) + 씬 단위 매니저 (Background, Character, Home) |
| `Systems` | 대사/스토리/튜토리얼 시스템과 데이터 클래스 |
| `Title`, `Guild` | 각 씬 전용 UI 스크립트 |
| `Battle` | 전투 규칙(`BattleManager`) / 상태(`BattleState`) / UI(`BattleView`) / 상수(`BattleDefs`) / 캐릭터 데이터(`GameData`) |
| `Data` | ScriptableObject 데이터 (`AudioData`) |

## 배틀 씬 UI

- `04_Battle`의 `Canvas > BattleHUD`에서 공격·스킬 버튼, HP 바, 전투 메시지와 파티 카드의 배치를 편집한다. `BattleView`의 Inspector에서 각 요소의 연결을 확인할 수 있다.
- `Canvas > EpisodePanels`에서 에피소드별 화면을 편집하고, 각 패널의 `StorySystem > Story Lines`에서 대사를 수정한다. 마지막 대사의 **전투 시작**을 누르면 전투 HUD가 표시된다.
- 길드에서 에피소드를 선택하거나 `04_Battle`을 직접 실행한다. 길드에서 전달받은 에피소드가 없으면 `BattleEpisodeReceiver`의 `Preview Episode Id`를 사용한다.

## 규칙

- 씬 이름, 저장 키는 문자열을 직접 쓰지 않고 `SceneNames`, `SaveKeys` 를 사용한다.
- 공용 매니저는 `Singleton<T>`를 사용하며, 씬을 넘어 유지할 매니저는 `protected override bool Persistent => true;`로 지정한다. 각 에피소드의 `StorySystem`은 해당 패널에 배치한다.
- Inspector 에 연결되는 `public` 필드 이름을 바꾸면 씬 연결이 끊기므로 주의한다. (바꿔야 하면 `[FormerlySerializedAs]` 사용)
- 파일 이름은 클래스 이름과 같게 한다.
