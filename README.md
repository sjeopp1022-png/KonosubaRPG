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
| `Battle` | 전투 진행(`BattleManager`) / 규칙 설정(`BattleRules`) / 상태(`BattleState`) / UI(`BattleView`) / 에피소드 전투 데이터(`EpisodeBattleData`) |
| `Data` | ScriptableObject 데이터 (`AudioData`) |

## 배틀 씬 Inspector 설정

- **에피소드 연결** — `BattleEpisodeReceiver > Episode Panels`에서 패널과 `StorySystem`을 선택한다. 항목의 `Episode Id`, `Battle Data > Episode Id`, 길드 버튼에 전달하는 ID를 일치시킨다. `Disabled`로 항목을 보관할 수 있으며 같은 ID의 활성 항목은 하나만 등록한다.
- **대사와 연출** — 수신기 Inspector 하단의 **연결된 전투 전 대사**에서 에피소드를 골라 대화창과 전투 전 대사를 편집한다. `Victory Story`와 `Defeat Story`는 각 에피소드 항목에 있다. 대사마다 배경, 초상, 화자 위치, BGM, SFX를 지정할 수 있다. 대사 속도는 `DialogueSystem > Typing Speed`, 화면 전환 시간은 `BackgroundManager > Fade Time`에서 편집한다. `Skip Intro`, `Skip Victory Story`, `Skip Defeat Story`는 기존 대사를 저장한 채 재생을 건너뛴다.
- **에피소드별 편성** — `Battle Data > Party`에 아군 1~4명을 등록한다. 목록 순서가 HUD의 슬롯과 행동 순서가 된다. 각 멤버의 캐릭터, HP, 공격력, 기본 공격과 스킬을 설정한다. `Custom`은 직접 지정한 이름과 초상화를 사용한다.
- **에피소드별 스킬** — 아군의 `Skill > Effect`에서 캐릭터 기본 스킬, 스킬 없음, 적 약화, 회복·강화, 피해, 도발을 고른다. `Override Values`를 켜면 해당 아군의 쿨타임, 지속 턴, 배율, 회복률, 누적 배율, 휴식 라운드를 따로 편집한다. 각 효과에 해당하는 수치만 적용된다.
- **에피소드별 적** — `Battle Data`에서 적 이름·이미지, HP, 공격력, 공격 이름, 대상 선택 방식, 전투 BGM을 편집한다. 비워 둔 적 이름·이미지는 씬에 배치된 표시를 사용하고, BGM이 비어 있으면 현재 음악을 이어간다.
- **전투 규칙과 HUD** — `GameManager > BattleManager > Rules`에서 행동 간격, 쿨타임, 스킬 배율과 지속 턴을 편집한다. 결과 표시 시간은 `Result Display Delay`에서 바꾼다. `Canvas > BattleHUD`의 Inspector와 씬 뷰에서 버튼, HP 바, 적 표시와 각 요소의 배치를 편집한다.
- **완료 동작** — 에피소드별로 시작·종료 버튼 문구와 승리·패배 후 이동할 씬을 지정한다. 이동 씬이 비어 있으면 `03_Guild`를 사용한다. 수신기의 **Inspector 이벤트**에서 전투 시작, 승리, 패배, 에피소드 완료 시 호출할 함수를 연결할 수 있다.
- **직접 미리보기** — 수신기의 `Enable Editor Preview`를 켜고 활성 항목의 `Preview Episode Id`를 지정한 뒤 `04_Battle`을 재생한다. 길드에서 넘어온 ID가 있으면 그 ID가 우선한다. 공통 오디오까지 확인하려면 `00_Boot`에서 시작한다.

## 규칙

- 씬 이름, 저장 키는 문자열을 직접 쓰지 않고 `SceneNames`, `SaveKeys` 를 사용한다.
- 공용 매니저는 `Singleton<T>`를 사용하며, 씬을 넘어 유지할 매니저는 `protected override bool Persistent => true;`로 지정한다. 각 에피소드의 `StorySystem`은 해당 패널에 배치한다.
- Inspector 에 연결되는 `public` 필드 이름을 바꾸면 씬 연결이 끊기므로 주의한다. (바꿔야 하면 `[FormerlySerializedAs]` 사용)
- 파일 이름은 클래스 이름과 같게 한다.
