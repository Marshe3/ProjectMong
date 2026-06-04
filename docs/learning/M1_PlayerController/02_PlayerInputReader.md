# 02_PlayerInputReader

## 이번 작업 요약

Step 02에서는 `PlayerInputReader`를 만들었다.

이 스크립트는 Unity Input System의 `PlayerInput` 컴포넌트가 보내는 입력 콜백을 받아서, 다른 플레이어 스크립트가 읽기 쉬운 상태값으로 보관한다.

중요한 점은 `PlayerInputReader`가 플레이어를 직접 움직이지 않는다는 것이다.
이 스크립트는 입력만 모으고, 실제 이동은 나중에 `PlayerMotor`가 처리한다.

## 변경된 파일

```text
Assets/_Project/Scripts/Player/PlayerInputReader.cs
```

## 직접 따라 칠 코드

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

namespace Mong.Player
{
    // PlayerInput 컴포넌트가 받은 입력을 다른 플레이어 스크립트가 읽기 쉬운 형태로 보관한다.
    public sealed class PlayerInputReader : MonoBehaviour
    {
        // 좌우 이동 입력이다. A/D, 방향키, 게임패드 스틱 입력을 Vector2로 저장한다.
        public Vector2 MoveInput { get; private set; }

        // 점프 버튼을 누른 순간 true가 된다.
        public bool JumpPressed { get; private set; }

        // 점프 버튼을 뗀 순간 true가 된다. 가변 점프 높이를 만들 때 사용한다.
        public bool JumpReleased { get; private set; }

        // 대시 버튼을 누른 순간 true가 된다. 나중에 대시 처리 후 false로 되돌릴 예정이다.
        public bool DashPressed { get; private set; }

        // PlayerInput의 Move 액션에서 호출된다.
        public void OnMove(InputAction.CallbackContext context)
        {
            // Move 액션은 Vector2 입력이다. 좌우 이동은 주로 x 값을 사용한다.
            MoveInput = context.ReadValue<Vector2>();
        }

        // PlayerInput의 Jump 액션에서 호출된다.
        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                JumpPressed = true;
            }

            if (context.canceled)
            {
                JumpReleased = true;
            }
        }

        // PlayerInput의 Dash 액션에서 호출된다.
        public void OnDash(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                DashPressed = true;
            }
        }

        // PlayerMotor가 점프 입력을 처리한 뒤 호출해서 같은 입력이 반복 처리되지 않게 한다.
        public void ConsumeJumpPressed()
        {
            JumpPressed = false;
        }

        // PlayerMotor가 점프 버튼 떼기 입력을 처리한 뒤 호출한다.
        public void ConsumeJumpReleased()
        {
            JumpReleased = false;
        }

        // PlayerMotor가 대시 입력을 처리한 뒤 호출해서 대시가 계속 반복되지 않게 한다.
        public void ConsumeDashPressed()
        {
            DashPressed = false;
        }
    }
}
```

## 파일의 역할

`PlayerInputReader`는 입력과 이동 로직을 분리하기 위한 클래스다.

- `PlayerInputReader`: 키보드, 게임패드 입력을 읽어서 상태로 저장한다.
- `PlayerMotor`: 저장된 입력 상태를 읽고 Rigidbody2D를 움직인다.

이렇게 나누면 입력 방식이 바뀌어도 이동 물리 코드를 크게 고치지 않아도 된다.

## 핵심 클래스/필드/메서드 설명

### `MonoBehaviour`

`PlayerInputReader`는 Unity GameObject에 붙일 컴포넌트다.
그래서 `MonoBehaviour`를 상속한다.

### `MoveInput`

```csharp
public Vector2 MoveInput { get; private set; }
```

좌우 이동 입력을 저장한다.
M1에서는 주로 `MoveInput.x`만 사용하게 된다.

### `JumpPressed`

점프 버튼을 누른 순간 `true`가 된다.
나중에 `PlayerMotor`가 이 값을 보고 점프 버퍼와 코요테 타임 처리를 한다.

### `JumpReleased`

점프 버튼을 뗀 순간 `true`가 된다.
나중에 가변 점프 높이를 만들 때 사용한다.

예를 들어 버튼을 빨리 떼면 상승 속도를 줄여서 낮게 점프하게 만들 수 있다.

### `DashPressed`

대시 버튼을 누른 순간 `true`가 된다.
대시는 버튼을 누른 순간 한 번 발동하면 되므로 현재는 `started`만 사용한다.

## Input System 콜백 설명

### `OnMove`

```csharp
public void OnMove(InputAction.CallbackContext context)
{
    MoveInput = context.ReadValue<Vector2>();
}
```

`Move` 액션이 호출할 함수다.
`Move`는 Vector2 타입 입력이므로 `ReadValue<Vector2>()`로 값을 읽는다.

### `OnJump`

```csharp
if (context.started)
{
    JumpPressed = true;
}

if (context.canceled)
{
    JumpReleased = true;
}
```

- `context.started`: 버튼을 누른 순간.
- `context.canceled`: 버튼을 뗀 순간.

점프는 누른 순간과 뗀 순간이 둘 다 중요하다.

### `OnDash`

```csharp
if (context.started)
{
    DashPressed = true;
}
```

대시는 누른 순간만 저장한다.
버튼을 떼는 순간은 현재 M1 대시에는 필요하지 않다.

## Consume 메서드가 필요한 이유

`JumpPressed` 같은 값은 한 번 `true`가 되면 자동으로 `false`가 되지 않는다.

그래서 나중에 `PlayerMotor`가 입력을 처리한 뒤 다음처럼 꺼줘야 한다.

```csharp
if (inputReader.JumpPressed)
{
    // 점프 처리
    inputReader.ConsumeJumpPressed();
}
```

이걸 하지 않으면 한 번 누른 점프가 여러 번 반복 처리될 수 있다.

## 실행 흐름

```mermaid
flowchart LR
    A["Keyboard / Gamepad"] --> B["PlayerInput"]
    B --> C["PlayerInputReader callbacks"]
    C --> D["MoveInput / JumpPressed / DashPressed"]
    D --> E["PlayerMotor later"]
```

현재 Step 02에서는 `PlayerInputReader`까지만 만든다.
`PlayerMotor`는 Step 04부터 이 값을 읽게 된다.

## Unity Editor 설정 방법

나중에 Step 07에서 자세히 연결한다.
현재 기억할 연결 방향은 다음과 같다.

1. Player GameObject에 `PlayerInput` 컴포넌트를 붙인다.
2. Input Actions에 `Move`, `Jump`, `Dash` 액션을 만든다.
3. `PlayerInput`의 Behavior를 Send Messages 또는 Unity Events 방식으로 연결한다.
4. `Move`는 `OnMove`, `Jump`는 `OnJump`, `Dash`는 `OnDash`로 연결한다.

추정: 정확한 연결 방식은 프로젝트의 Input Actions 설정을 확인한 뒤 Step 07에서 확정한다.

## 테스트 방법

Unity Editor에서 확인할 것:

- Console에 컴파일 에러가 없는지 확인한다.
- `PlayerInputReader`가 Player GameObject에 컴포넌트로 붙는지 확인한다.
- Input Actions 연결은 Step 07에서 최종 확인한다.

## 자주 생기는 문제

- `using UnityEngine.InputSystem;`을 빼먹으면 `InputAction.CallbackContext`를 찾지 못한다.
- `PlayerInputReader`가 `MonoBehaviour`를 상속하지 않으면 GameObject에 컴포넌트로 붙일 수 없다.
- `JumpPressed`를 처리한 뒤 `ConsumeJumpPressed()`를 호출하지 않으면 같은 점프 입력이 반복 처리될 수 있다.
- Input Action 이름과 콜백 연결 이름이 맞지 않으면 함수가 호출되지 않는다.

## 아직 검증하지 못한 것

Codex는 Unity Editor Play Mode를 실행하지 않았다.

따라서 실제 입력 콜백 호출 여부는 Unity Editor에서 직접 확인해야 한다.
