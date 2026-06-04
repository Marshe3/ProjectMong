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

