using UnityEngine;
using UnityEngine.InputSystem;

namespace Mong.Player
{
    // PlayerInput 컴포넌트가 받은 입력을 다른 플레이어 스크립트가 읽기 쉬운 형태로 보관한다.
    public sealed class PlayerInputReader : MonoBehaviour
    {
        // 좌우 이동 입력이다. A/D, 방향키, 게임패드 스틱 입력을 Vector2로 저장한다
        public Vector2 MoveInput { get; private set; }

        // 점프 버튼을 누른 순간 true가 된다.
        public bool JumpPressed { get; private set; }

        // 점프 버튼을 뗀 순간 true가 된다. 가변 점프 높이를 만들 때 사용한다.
        public bool JumpReleased { get; private set; }

        // 대시 버튼을 누른 순간 true가 된다. 나중에 대시 처리 후 false로 되돌릴 예정이다.
        public bool DashPressed { get; private set; }

        // playerInput의 Move 액션에서 호출된다.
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

        // PlayerInput의 Dash 액션에서 호출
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
