using Mong.Data;
using UnityEngine;

namespace Mong.Player
{
    // PlayerInputReader와 MovementConfig를 읽어서 Rigidbody2D를 움직이는 컴포넌트다.
    // 일단 수평이동만
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private MovementConfig movementConfig;

        private void Reset()
        {
            // Player와 같은 GameObject에 있는 컴포넌트를 자동으로 찾아 Inspector에 넣어준다
            body = GetComponent<Rigidbody2D>();
            inputReader = GetComponent<PlayerInputReader>();
        }

        private void FixedUpdate()
        {
            float inputX = inputReader.MoveInput.x;
            float targetSpeed = inputX * movementConfig.MoveSpeed;

            Vector2 currentVelocity = body.linearVelocity;
            float speedDifference = targetSpeed - currentVelocity.x;

            // 입력이 있으면 가속, 입력이 없으면 감속을 사용한다.
            float accelerationRate = Mathf.Abs(targetSpeed) > 0.01f
                ? movementConfig.Acceleration
                : movementConfig.Deceleration;

            float movement = speedDifference * accelerationRate * Time.fixedDeltaTime;

            currentVelocity.x += movement;
            body.linearVelocity = currentVelocity;
        }
    }
}
