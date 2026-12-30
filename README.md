# KonosubaRPG

Unity 6 (6000.5.x) / URP 2D 로 만드는 코노스바 팬 RPG.

## 씬 흐름

`00_Boot` → `01_Title` → `02_Home` → `03_Guild` → `04_Battle` → 길드 복귀

- `02_Home`에서 `StoryPanel` → `TutorialPanel` → `HomePanel` 순서로 표시한다. 홈의 **길드**를 누르면 길드 씬으로 이동한다.
- `03_Guild`의 **스토리** 목록에서 고른 에피소드 ID를 `04_Battle`로 전달한다.
- `04_Battle`은 선택한 패널의 전투 전 대사 → 전투 → 승리·패배 후속 대사 → 길드 복귀 순서로 진행한다.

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
- `BattleEpisodeReceiver > Episode Panels`의 각 항목에서 `Episode Id`, `Target Panel`, `Story`, `Battle Data`, `Victory Story`, `Defeat Story`를 편집한다. `Battle Data > Episode Id`는 같은 항목의 에피소드 ID와 일치해야 한다.
- 전투 전 대사는 각 패널의 `StorySystem > Story Lines`에 저장한다. 전투 전후 모두 같은 패널의 `Story Dialogue Box`에서 재생한다.
- 정상 진입은 `00_Boot`에서 시작해 길드의 에피소드를 선택한다. 배틀 씬에 전달된 ID가 없거나 등록된 단일 항목과 일치하지 않으면 수신기에 오류가 표시된다.

## 규칙

- 씬 이름, 저장 키는 문자열을 직접 쓰지 않고 `SceneNames`, `SaveKeys` 를 사용한다.
- 공용 매니저는 `Singleton<T>`를 사용하며, 씬을 넘어 유지할 매니저는 `protected override bool Persistent => true;`로 지정한다. 각 에피소드의 `StorySystem`은 해당 패널에 배치한다.
- Inspector 에 연결되는 `public` 필드 이름을 바꾸면 씬 연결이 끊기므로 주의한다. (바꿔야 하면 `[FormerlySerializedAs]` 사용)
- 파일 이름은 클래스 이름과 같게 한다.
