using UnityEngine;

/// <summary>
/// No-op movement feature cho dummy player physics-only.
/// Giữ lại để code cũ không bị lỗi nếu còn GetFeature<_TestPlayerMovement>().
/// </summary>
public class _TestPlayerMovement : FeatureBase<_TestPlayerController>
{
    public float targetSpeed = 0f;

    public void SetMovement(Vector2 direction, float speed)
    {
        // Physics-only: không lưu movement và không set Rigidbody velocity.
    }

    public override void UpdateFeature()
    {
        base.UpdateFeature();
        // Physics-only: không set Owner.Rb.linearVelocity.
    }
}
