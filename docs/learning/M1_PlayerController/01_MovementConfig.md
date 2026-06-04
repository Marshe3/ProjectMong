# 01_MovementConfig

## 이번 작업 요약

Step 01에서는 `MovementConfig` ScriptableObject를 만들었다.

이 파일은 플레이어를 직접 움직이는 코드가 아니다.
대신 이동, 점프, 낙하, 대시에 필요한 숫자들을 Unity Inspector에서 조절할 수 있게 모아 두는 설정표 역할을 한다.

M1의 다음 스크립트들은 이 설정값을 읽어서 사용한다.

- `PlayerInputReader`: 입력을 읽는다.
- `GroundCheck`: 땅에 닿았는지 확인한다.
- `PlayerMotor`: `MovementConfig` 값을 사용해서 실제 물리 이동을 처리한다.

## 변경된 파일

```text
Assets/_Project/Scripts/Data/MovementConfig.cs
```

## 직접 따라 칠 코드

```csharp
using UnityEngine;

namespace Mong.Data
{
    // Unity Project 창에서 우클릭 메뉴로 MovementConfig 에셋을 만들 수 있게 해준다.
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Mong/Data/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [Header("Horizontal Movement")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float acceleration = 80f;
        [SerializeField] private float deceleration = 90f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 14f;
        [SerializeField, Range(0.1f, 1f)] private float jumpCutMultiplier = 0.5f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.1f;
        [SerializeField] private float maxFallSpeed = 18f;

        [Header("Dash")]
        [SerializeField] private float dashSpeed = 18f;
        [SerializeField] private float dashDuration = 0.15f;
        [SerializeField] private float dashCooldown = 0.5f;

        // M1에서는 플래그만 준비하고, 실제 무적 처리는 M2 전투 단계에서 연결한다.
        [SerializeField] private bool dashInvulnerabilityEnabled = true;

        // 다른 스크립트는 값을 읽기만 하고 직접 바꾸지 못하게 public 프로퍼티로 제공한다.
        public float MoveSpeed => moveSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float JumpForce => jumpForce;
        public float JumpCutMultiplier => jumpCutMultiplier;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;
        public float MaxFallSpeed => maxFallSpeed;
        public float DashSpeed => dashSpeed;
        public float DashDuration => dashDuration;
        public float DashCooldown => dashCooldown;
        public bool DashInvulnerabilityEnabled => dashInvulnerabilityEnabled;
    }
}
```

## 파일의 역할

`MovementConfig`는 `ScriptableObject`다.

`ScriptableObject`는 씬에 붙는 컴포넌트가 아니라, Project 창에 `.asset` 파일로 만들어 두는 데이터 에셋이다.
플레이어마다 같은 이동 설정을 공유하거나, 나중에 캐릭터별 이동 설정을 바꾸고 싶을 때 유용하다.

## 핵심 코드 설명

### `namespace Mong.Data`

프로젝트 규칙에 따라 모든 코드는 `Mong` 아래에 둔다.
이 파일은 설정 데이터이므로 `Mong.Data` 네임스페이스를 사용한다.

### `[CreateAssetMenu]`

이 속성 덕분에 Unity Editor에서 다음 메뉴가 생긴다.

```text
Create > Mong > Data > Movement Config
```

이 메뉴로 `MovementConfig` 에셋을 만들 수 있다.

### `[SerializeField] private`

예시:

```csharp
[SerializeField] private float moveSpeed = 8f;
```

뜻은 두 가지다.

- `private`: 다른 코드가 이 필드를 직접 바꾸지 못하게 한다.
- `[SerializeField]`: Unity Inspector에서는 값을 볼 수 있고 수정할 수 있게 한다.

즉, 튜닝은 Inspector에서 하고, 코드 구조는 안전하게 유지하는 방식이다.

### 읽기 전용 public 프로퍼티

예시:

```csharp
public float MoveSpeed => moveSpeed;
```

다른 스크립트는 `MoveSpeed`를 읽을 수 있다.
하지만 `MoveSpeed = 20f`처럼 직접 바꿀 수는 없다.

나중에 `PlayerMotor`에서는 대략 이런 식으로 읽는다.

```csharp
float targetSpeed = inputX * movementConfig.MoveSpeed;
```

## 튜닝값별 의미

- `moveSpeed`: 좌우 이동의 목표 속도.
- `acceleration`: 입력 방향으로 속도가 증가하는 정도.
- `deceleration`: 입력을 놓았을 때 속도가 줄어드는 정도.
- `jumpForce`: 점프를 시작할 때 위쪽으로 주는 힘.
- `jumpCutMultiplier`: 점프 버튼을 빨리 뗐을 때 상승 속도를 줄이는 비율.
- `coyoteTime`: 발판에서 떨어진 직후에도 잠깐 점프를 허용하는 시간.
- `jumpBufferTime`: 착지 직전에 누른 점프 입력을 잠깐 기억하는 시간.
- `maxFallSpeed`: 아래로 떨어질 수 있는 최대 속도.
- `dashSpeed`: 대시 중 속도.
- `dashDuration`: 대시가 유지되는 시간.
- `dashCooldown`: 대시 후 다시 대시할 수 있을 때까지의 시간.
- `dashInvulnerabilityEnabled`: 대시 중 무적을 사용할지 나타내는 플래그. 실제 무적 처리는 M2에서 연결한다.

## 실행 흐름

```mermaid
flowchart LR
    A["MovementConfig asset"] --> B["PlayerMotor"]
    C["PlayerInputReader"] --> B
    D["GroundCheck"] --> B
    B --> E["Rigidbody2D.linearVelocity"]
```

Step 01에서는 `MovementConfig`만 만든다.
`PlayerMotor`는 Step 04부터 만들기 때문에, 지금은 아직 실제 이동이 일어나지 않는다.

## Unity Editor 설정 방법

1. Unity Editor의 Project 창에서 `Assets/_Project/Data/` 폴더를 만든다.
2. `Assets/_Project/Data/` 폴더 안에서 우클릭한다.
3. `Create > Mong > Data > Movement Config`를 선택한다.
4. 생성된 에셋 이름을 `DefaultMovementConfig`로 바꾼다.
5. Inspector에서 `Horizontal Movement`, `Jump`, `Dash` 섹션이 보이는지 확인한다.

추정: `Assets/_Project/Data/`는 코드가 아니라 ScriptableObject 에셋 인스턴스를 보관하는 폴더로 사용할 예정이다.

## 테스트 방법

Unity Editor에서 확인할 것:

- Console에 C# 컴파일 에러가 없는지 확인한다.
- Project 창 우클릭 메뉴에 `Mong > Data > Movement Config`가 보이는지 확인한다.
- `DefaultMovementConfig` 에셋을 만들었을 때 Inspector에 각 튜닝값이 보이는지 확인한다.

## 자주 생기는 문제

- 파일 이름과 클래스 이름이 다르면 Unity가 스크립트를 제대로 인식하지 못할 수 있다.
- `ScriptableObject`는 GameObject에 붙이는 컴포넌트가 아니다. Project 창에서 에셋으로 만든다.
- `JumpCutMultiplier` 필드만 만들고 public 프로퍼티를 빼먹으면 나중에 `PlayerMotor`가 값을 읽지 못한다.
- `dashInvulnerabilityEnabled`는 지금 무적을 구현하는 코드가 아니다. M2 전투/피격 시스템과 연결할 준비만 해 둔 값이다.

## 아직 검증하지 못한 것

Codex는 Unity Editor Play Mode를 실행하지 않았다.

따라서 다음 항목은 사용자가 Unity Editor에서 직접 확인해야 한다.

- ScriptableObject 생성 메뉴 표시 여부.
- `DefaultMovementConfig` 에셋 생성 가능 여부.
- Inspector 튜닝값 표시 여부.
