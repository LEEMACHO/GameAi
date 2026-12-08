# GameAi 프로젝트 규칙

## 1. 프로젝트 환경
- **엔진**: Unity 6.3 LTS (6000.3.30f1)
- **템플릿 / 렌더 파이프라인**: Universal 2D (URP, `com.unity.render-pipelines.universal` 17.3.0)
- **입력**: 새 Input System (`com.unity.inputsystem` 1.20.1)
  - Player Settings의 Active Input Handling은 "Input System Package (New)"로 되어 있다.
  - 레거시 `UnityEngine.Input` API(`Input.GetKey`, `Input.GetAxis` 등)는 쓰지 않는다.
  - `InputAction` / `.inputactions` 에셋이나 `Keyboard.current` 같은 API를 쓴다.
- **버전 관리**: GitHub (GitHub Desktop), 저장소 `LEEMACHO/GameAi`

## 2. 에디터 조작
- Unity 에디터는 **`unity` CLI**로 조작한다. 열려 있는 에디터에 연결해서 쓴다.
  - `unity status`: 연결된 에디터 상태 확인
  - `unity command`: 명령 그룹 목록 보기. `unity command <group>`으로 그룹의 개별 명령을 본다.
  - `unity recompile`: 스크립트를 다시 컴파일하고 컴파일 에러를 확인한다.
  - `unity test`: EditMode/PlayMode 테스트 실행
  - 어떤 명령을 써야 할지 모르겠으면 `unity commands --grep <term>`이나 `unity skill show`를 쓴다.
- 씬, 프리팹, 에셋(`.unity`, `.prefab`, `.asset`, `.meta`) 파일은 YAML을 직접 고치지 말고 CLI로 수정한다.
- 파일 이동·이름 변경도 반드시 에디터 기능(CLI)으로 한다. (.meta 연결 유지)
- 스크립트를 수정한 뒤에는 `unity recompile`로 컴파일 에러가 없는지 확인한다.

## 3. 작업 규칙
- 작업이 끝나면 **커밋하기 전에 반드시 사용자에게 변경 내용을 보여 주고 확인을 받는다.** 확인 없이 커밋하거나 푸시하지 않는다.
- 기존 파일을 통째로 덮어쓰지 말고, 필요한 부분만 수정한다. 특히 CLAUDE.md는 기존 내용을 지우지 않는다.

## 4. 폴더 규칙
종류별로 크게 나누고, 그 안에서 기능별로 나눈다.

```
Assets/
├─ _Project/
│  ├─ Scripts/
│  │  ├─ Player/
│  │  ├─ Enemy/
│  │  ├─ Weapon/
│  │  ├─ UI/
│  │  ├─ Common/      # 여러 기능이 같이 쓰는 것
│  │  └─ Editor/      # 에디터 전용 스크립트
│  ├─ Prefabs/
│  ├─ Sprites/
│  ├─ Animations/
│  ├─ Materials/
│  ├─ Physics2D/      # Physics Material 2D
│  ├─ Data/           # ScriptableObject
│  ├─ Audio/
│  ├─ Scenes/
│  │  └─ _Test/       # 실험용 씬
│  └─ Settings/       # Input Actions, URP 설정
├─ ThirdParty/        # 에셋스토어·외부 에셋
└─ Plugins/
```

- 기능 폴더 이름(Player, Enemy, Weapon, UI, Common)은 모든 종류 폴더에서 똑같이 쓴다.
- 새 기능이 생기면 필요한 종류 폴더마다 같은 이름으로 하위 폴더를 만든다.
- Resources 폴더는 만들지 않는다.

## 5. 에셋 이름 규칙
형식: `접두어_기능_세부_변형` (예: `SPR_Player_Run_01`)
- 단어 구분은 `_`, 단어 안은 대문자로 시작 (`HealthBar`)
- 한글·공백·특수문자 금지
- 번호는 두 자리 (`_01`)

| 종류 | 접두어 | 예시 |
|---|---|---|
| 프리팹 | PF_ | PF_Player |
| 스프라이트 | SPR_ | SPR_Player_Idle_01 |
| 스프라이트 시트 | SHT_ | SHT_Player_Run |
| 애니메이션 클립 | ANI_ | ANI_Player_Jump |
| 애니메이터 컨트롤러 | AC_ | AC_Player |
| 머티리얼 | MAT_ | MAT_Ground |
| 피직스 머티리얼 2D | PM2D_ | PM2D_Ice |
| 셰이더 그래프 | SG_ | SG_Flash |
| 효과음 / 배경음 | SFX_ / BGM_ | SFX_Gun_Fire, BGM_Stage01 |
| ScriptableObject | SO_ | SO_PlayerStats |
| 씬 | SC_ | SC_Stage01, SC_Test_Movement |
| 타일 / 팔레트 | TL_ / TP_ | TL_Grass, TP_Forest |
| 폰트 | FNT_ | FNT_Main |

## 6. C# 코드 규칙
| 대상 | 규칙 | 예시 |
|---|---|---|
| 파일 / 클래스 | PascalCase, 파일명 = 클래스명 | PlayerMovement.cs |
| 메서드 | PascalCase, 동사로 시작 | Jump(), TakeDamage() |
| public 속성 | PascalCase | MaxHealth, IsGrounded |
| private 변수 | _camelCase | _moveSpeed |
| 인스펙터 변수 | [SerializeField] private _camelCase | [SerializeField] private float _jumpForce; |
| 지역 변수 / 매개변수 | camelCase | direction |
| 상수 | PascalCase | const float MaxSpeed = 10f; |
| bool | is / has / can 으로 시작 | _isGrounded, _canShoot |
| 이벤트 | On~ | OnDied, OnHealthChanged |
| 인터페이스 | I~ | IDamageable |
| enum | 타입·값 PascalCase | PlayerState { Idle, Run, Jump } |
| ScriptableObject 클래스 | ~Data / ~Config | PlayerData, WeaponConfig |
| 에디터 스크립트 | ~Editor / ~Window | PlayerSetupEditor |

- 스크립트 이름은 "기능 + 역할" (PlayerMovement, PlayerHealth, PlayerShooter)
- 한 스크립트는 한 역할만 맡는다.
- ~Manager, ~Controller 같은 애매한 이름은 꼭 필요할 때만 쓴다 (GameManager, AudioManager 등).

## 7. 에디터 안 이름 규칙
| 대상 | 규칙 | 예시 |
|---|---|---|
| Hierarchy 오브젝트 | PascalCase, 접두어 없음 | Player, GroundTilemap |
| 정리용 빈 오브젝트 | --- 이름 --- | --- Environment --- |
| 태그 / 레이어 | PascalCase | Player, Enemy, Ground, Projectile |
| 애니메이터 파라미터 | PascalCase | Speed, IsGrounded, Jump |
| Input Action | 맵·액션 PascalCase | Player → Move, Jump, Fire |
| 소팅 레이어 (뒤→앞) | 고정 순서 | Background, Ground, Characters, Effects, UI |
