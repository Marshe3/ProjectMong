# 03_GroundCheck

## 이번 작업 요약

Step 03에서는 `GroundCheck`를 만들었다.

이 스크립트는 플레이어를 직접 움직이지 않는다.
대신 플레이어 발밑에 작은 원을 검사해서, 그 원이 바닥 Collider2D와 겹치는지 확인한다.

나중에 `PlayerMotor`는 `GroundCheck.IsGrounded` 값을 읽어서 다음 판단에 사용한다.

- 지금 점프할 수 있는가?
- 코요테 타임을 시작해야 하는가?
- 점프 버퍼 입력을 착지 순간 실행할 수 있는가?

## 변경된 파일

```text
Assets/_Project/Scripts/Player/GroundCheck.cs
```

## 직접 따라 칠 코드

```csharp
using UnityEngine;

namespace Mong.Player
{
    // 플레이어 발밑에 작은 원을 검사해서 땅에 닿아 있는지 알려준다.
    public sealed class GroundCheck : MonoBehaviour
    {
        [Header("Ground Check")]
        [SerializeField] private Vector2 checkOffset = new Vector2(0f, -0.55f);
        [SerializeField] private float checkRadius = 0.12f;
        [SerializeField] private LayerMask groundLayers;

        public bool IsGrounded { get; private set; }

        private Vector2 CheckPosition => (Vector2)transform.position + checkOffset;

        private void FixedUpdate()
        {
            Collider2D groundHit = Physics2D.OverlapCircle(CheckPosition, checkRadius, groundLayers.value);
            IsGrounded = groundHit != null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(CheckPosition, checkRadius);
        }
    }
}
```

## 파일의 역할

`GroundCheck`는 플레이어가 바닥에 닿아 있는지 알려주는 센서 역할의 컴포넌트다.

M1 컨트롤러에서는 점프 로직을 만들기 전에 접지 판정이 먼저 필요하다.
점프는 단순히 버튼을 눌렀다고 항상 실행되면 안 되고, 보통은 땅에 닿아 있거나 코요테 타임 안에 있을 때만 실행되어야 한다.

그래서 Step 03에서는 이동이나 점프를 만들지 않고, `IsGrounded`라는 읽기 쉬운 상태값만 준비한다.

## 핵심 클래스/필드/메서드 설명

### `GroundCheck : MonoBehaviour`

`GroundCheck`는 Player GameObject에 붙일 컴포넌트다.
그래서 Unity 컴포넌트의 기본 클래스인 `MonoBehaviour`를 상속한다.

### `checkOffset`

```csharp
[SerializeField] private Vector2 checkOffset = new Vector2(0f, -0.55f);
```

플레이어 중심에서 어느 위치를 검사할지 정하는 값이다.

`transform.position`은 보통 플레이어 몸의 중심에 있다.
하지만 접지 판정은 발밑에서 해야 하므로, y 값을 음수로 내려서 검사 위치를 발 쪽으로 옮긴다.

### `checkRadius`

```csharp
[SerializeField] private float checkRadius = 0.12f;
```

발밑에 그릴 원의 크기다.

값이 너무 작으면 바닥에 닿아도 접지 판정이 끊길 수 있다.
값이 너무 크면 옆 벽이나 애매한 위치도 바닥처럼 감지할 수 있다.

### `groundLayers`

```csharp
[SerializeField] private LayerMask groundLayers;
```

어떤 레이어를 바닥으로 볼지 정하는 값이다.

예를 들어 나중에 `Ground` 레이어를 만들고 바닥 오브젝트를 그 레이어로 지정한 뒤, `GroundCheck`의 `Ground Layers`에 `Ground`를 체크한다.

플레이어 자신의 레이어를 `groundLayers`에 넣으면 자기 Collider2D를 바닥으로 착각할 수 있으므로 주의한다.

### `IsGrounded`

```csharp
public bool IsGrounded { get; private set; }
```

다른 스크립트가 읽을 수 있는 접지 상태다.

- `true`: 발밑 검사 원이 바닥 레이어 Collider2D와 겹쳤다.
- `false`: 바닥으로 볼 Collider2D를 찾지 못했다.

`private set`이 붙어 있으므로 다른 스크립트는 이 값을 직접 바꿀 수 없다.
값 변경은 `GroundCheck` 내부에서만 한다.

## 코드 블록별 설명

### 검사 위치 계산

```csharp
private Vector2 CheckPosition => (Vector2)transform.position + checkOffset;
```

현재 플레이어 위치에 `checkOffset`을 더해서 실제 검사 위치를 만든다.

`transform.position`은 `Vector3`이고, 2D 물리 검사는 `Vector2`를 주로 사용한다.
그래서 `(Vector2)transform.position`으로 변환한 뒤 `checkOffset`을 더한다.

### 접지 판정

```csharp
private void FixedUpdate()
{
    Collider2D groundHit = Physics2D.OverlapCircle(CheckPosition, checkRadius, groundLayers.value);
    IsGrounded = groundHit != null;
}
```

`FixedUpdate`는 Unity 물리 업데이트와 맞춰 호출된다.
접지 판정은 Rigidbody2D, Collider2D와 함께 쓰이므로 `FixedUpdate`에서 갱신한다.

`Physics2D.OverlapCircle`은 지정한 위치와 반지름으로 원을 하나 검사한다.
그 원 안에 `groundLayers`에 포함된 Collider2D가 있으면 `Collider2D`를 돌려준다.
없으면 `null`을 돌려준다.

```csharp
groundLayers.value
```

`LayerMask` 안에 들어 있는 실제 정수 마스크 값을 넘기는 부분이다.
Unity 버전이나 IDE 분석 상태에 따라 `LayerMask`를 그대로 넘겼을 때 빨간줄이 뜰 수 있으므로, 이 프로젝트에서는 `.value`를 명시해서 사용한다.

### Scene 뷰 디버그 표시

```csharp
private void OnDrawGizmosSelected()
{
    Gizmos.color = IsGrounded ? Color.green : Color.red;
    Gizmos.DrawWireSphere(CheckPosition, checkRadius);
}
```

Player GameObject를 선택했을 때 Scene 뷰에 접지 검사 원을 그린다.

- 초록색: 현재 `IsGrounded == true`
- 빨간색: 현재 `IsGrounded == false`

추정: Edit Mode에서는 `FixedUpdate`가 계속 도는 상황이 아니므로 색이 실제 접지 상태와 항상 일치하지 않을 수 있다.
그래도 원의 위치와 크기를 확인하는 용도로는 유용하다.

## 실행 흐름

```mermaid
flowchart LR
    A["Player transform.position"] --> B["CheckPosition"]
    C["checkOffset"] --> B
    B --> D["Physics2D.OverlapCircle"]
    E["checkRadius"] --> D
    F["groundLayers.value"] --> D
    D --> G["Collider2D found?"]
    G --> H["IsGrounded true / false"]
    H --> I["PlayerMotor later"]
```

Step 03에서는 `IsGrounded`까지만 만든다.
`PlayerMotor`는 Step 04와 Step 05에서 이 값을 읽어 수평 이동과 점프 판단에 사용한다.

## Unity Editor 설정 방법

자세한 프리팹 연결은 Step 07에서 정리한다.
현재 단계에서 기억할 기본 방향은 다음과 같다.

1. Player GameObject에 `GroundCheck` 컴포넌트를 붙인다.
2. 바닥 오브젝트에 Collider2D를 붙인다.
3. 바닥 오브젝트를 `Ground` 같은 바닥 전용 레이어로 지정한다.
4. Player의 `GroundCheck` 컴포넌트에서 `Ground Layers`에 바닥 레이어를 체크한다.
5. Player를 선택한 상태로 Scene 뷰에서 검사 원이 발밑에 오도록 `Check Offset`과 `Check Radius`를 조정한다.

추정: 현재 프로젝트의 실제 Player 프리팹과 Ground 레이어 구성은 Step 07에서 최종 확인할 예정이다.

## 테스트 방법

Unity Editor에서 확인할 것:

- Console에 C# 컴파일 에러가 없는지 확인한다.
- Player GameObject에 `GroundCheck` 컴포넌트가 붙는지 확인한다.
- `Ground Layers` 필드에서 바닥 레이어를 선택할 수 있는지 확인한다.
- Player를 선택했을 때 Scene 뷰에 발밑 검사 원이 보이는지 확인한다.
- Play Mode에서 바닥 위에 있을 때 `IsGrounded`가 true가 되는지 Inspector Debug 모드나 이후 `PlayerMotor` 연동으로 확인한다.

## 2026-06-05 Unity 테스트 메모

현재 Unity Editor에서 테스트용 바닥과 Player를 배치하는 단계까지 진행했다.

확인된 상태:

- Scene 뷰에서 바닥은 흰색 긴 사각형으로 보였다.
- Player는 초록색 캡슐 외곽선과 빨간 접지 검사 원으로 보였다.
- Play/Game 뷰에서 Player 모습이 보이지 않는 문제가 있었다.

원인:

- 초록색 캡슐 외곽선은 실제 캐릭터 그림이 아니라 `CapsuleCollider2D` 또는 선택 Gizmo다.
- Player GameObject에 `SpriteRenderer`와 Sprite가 없으면 Game 뷰에 실제 모습이 렌더링되지 않는다.

해결 방법:

1. Hierarchy에서 `Player`를 선택한다.
2. Inspector에서 `Add Component`를 누른다.
3. `Sprite Renderer`를 추가한다.
4. `Sprite Renderer > Sprite`에 임시 Sprite를 넣는다.
   - 예: `Square`, `Capsule`, 프로젝트에 있는 placeholder sprite.
5. `Color`를 파란색이나 노란색처럼 눈에 띄는 색으로 바꾼다.
6. `Order in Layer`를 `1` 정도로 둔다.
7. `Main Camera`가 2D 오브젝트를 보고 있는지 확인한다.

추천 카메라 기본값:

```text
Main Camera
  Position X: 0
  Position Y: 0
  Position Z: -10
  Projection: Orthographic
  Size: 5
```

2D 기본 배치:

```text
Player / Ground
  Position Z: 0

Main Camera
  Position Z: -10
```

현재 단계의 성공 기준:

- Scene 뷰에서 Player가 색 있는 캡슐 또는 사각형으로 보인다.
- Game 뷰에서 Play 했을 때 Player와 Ground가 함께 보인다.
- Player를 선택했을 때 발밑의 `GroundCheck` 원이 바닥 Collider2D와 겹친다.

## 2026-06-05 추가 확인

사용자가 Unity Editor에서 다음 상태를 확인했다.

- Player에 필요한 렌더링/물리 컴포넌트가 붙어 있다.
- Player가 Game 뷰에서 보인다.
- Player가 중력 영향을 받는다.
- Ground와 접촉된다.
- `GroundCheck` 검사 원이 발밑에서 바닥과 닿는 상태다.

따라서 Step 03의 Unity 배치 테스트는 통과로 보고, 다음 단계인 Step 04 `PlayerMotor` 수평 이동으로 넘어간다.

## 자주 생기는 문제

- `groundLayers`에 바닥 레이어를 체크하지 않으면 계속 `IsGrounded == false`가 된다.
- 바닥 오브젝트에 Collider2D가 없으면 `OverlapCircle`이 감지할 대상이 없다.
- Player 자신의 레이어를 `groundLayers`에 넣으면 자기 몸을 바닥으로 감지할 수 있다.
- `checkOffset`의 y 값이 너무 작거나 크면 검사 원이 발밑이 아니라 몸 안쪽이나 바닥 아래에 생긴다.
- `checkRadius`가 너무 작으면 살짝 떠 있거나 경계에 걸쳤을 때 접지 판정이 자주 끊긴다.
- `using UnityEngine;`을 빼먹으면 `Vector2`, `LayerMask`, `Physics2D`, `Gizmos`를 찾지 못한다.
- Player에 `SpriteRenderer`가 없으면 Scene 뷰에서 Collider 외곽선만 보이고 Game 뷰에는 실제 모습이 보이지 않을 수 있다.
- Main Camera가 Player를 보고 있지 않으면 Sprite가 있어도 Game 뷰에는 보이지 않는다.

## 아직 검증하지 못한 것

Codex는 Unity Editor Play Mode를 직접 실행하지 않았다.

따라서 다음 항목은 사용자가 Unity Editor에서 직접 확인해야 한다.

- 실제 Player 오브젝트에서 검사 원 위치가 발밑에 맞는지.
- 바닥 레이어와 Collider2D 설정이 올바른지.
- Play Mode에서 `IsGrounded`가 의도대로 true/false로 바뀌는지.
- Player에 SpriteRenderer를 붙인 뒤 Game 뷰에서 정상적으로 보이는지.
