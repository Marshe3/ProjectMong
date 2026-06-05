using UnityEngine;

namespace Mong.Data
{
    // Unity Project 창에서 우클릭 메뉴로 MovementConfig 에셋을 만들 수 있게 해준다
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Mong/Data/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [Header("Horizontal Movement")]
        // 좌우 입력을 끝까지 밀었을 때 도달할 목표 속도다.
        [SerializeField] private float moveSpeed = 8f;

        // 입력 방향으로 목표 속도까지 빨라지는 정도다.
        [SerializeField] private float acceleration = 80f;

        // 입력을 놓았을 때 서서히 멈추는 정도다.
        [SerializeField] private float deceleration = 90f;

        [Header("Jump")]
        // 점프를 시작할 때 위쪽으로 주는 힘이다.
        [SerializeField] private float jumpForce = 14f;

        // 점프 버튼을 빨리 뗐을 때 상승 속도를 줄이는 비율이다.
        [SerializeField, Range(0.1f, 1f)] private float jumpCutMultiplier = 0.5f;

        // 발판에서 살짝 떨어진 직후에도 점프를 허용하는 시간이다.
        [SerializeField] private float coyoteTime = 0.1f;

        // 착지 직전에 누른 점프 입력을 잠깐 기억하는 시간이다.
        [SerializeField] private float jumpBufferTime = 0.1f;

        // 아래로 떨어질 때 넘지 못하게 막는 최대 낙하 속도다.
        [SerializeField] private float maxFallSpeed = 18f;

        [Header("Dash")]
        // 대시 중 사용할 수평 이동 속도다.
        [SerializeField] private float dashSpeed = 18f;

        // 대시가 유지되는 시간이다.
        [SerializeField] private float dashDuration = 0.15f;

        // 대시 후 다시 대시할 수 있을 때까지 기다리는 시간이다.
        [SerializeField] private float dashCooldown = 0.5f;

        // M1에서는 플래그만 준비하고, 실제 무적 처리는 M2 전투 단계에서 연결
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
