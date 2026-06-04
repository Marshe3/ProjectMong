using UnityEngine;

namespace Mong.Data
{
    // Unity Project 창에서 우클릭 메뉴로 MovementConfig 에셋을 만들 수 있게 해준다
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