using UnityEngine;

/// <summary>
/// Bản no-op để Boss không tự set Rigidbody2D.velocity.
/// Có thể xóa component này khỏi Boss nếu không cần giữ kiến trúc FeatureBase.
/// </summary>
public class _TestBossMovement : FeatureBase<_TestBossController>
{
    public float targetSpeed = 0f;

    public void SetMovement(Vector2 direction, float speed)
    {
        // Physics-only: bỏ qua movement request.
    }

    public override void UpdateFeature()
    {
        base.UpdateFeature();
        // Không set Owner.Rb.linearVelocity.
    }
}
