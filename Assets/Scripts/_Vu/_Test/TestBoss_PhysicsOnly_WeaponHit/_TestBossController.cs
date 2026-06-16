using UnityEngine;

/// <summary>
/// Dummy boss dùng để test AI/Player.
/// Không tự di chuyển, không set velocity. Boss chỉ giữ Rigidbody2D/Collider2D để tham gia physics.
/// Vũ khí của Boss nên là child object riêng có Collider2D IsTrigger + SwordCollisionHandler.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class _TestBossController : Entity<_TestBossController>
{
    public Rigidbody2D Rb { get; private set; }
    public Collider2D BodyCollider { get; private set; }
    public Animator Anim { get; private set; }
    public SpriteRenderer Sprite { get; private set; }

    public bool IsFacingRight { get; private set; } = false;

    protected override void OnAwake()
    {
        base.OnAwake();

        Rb = GetComponent<Rigidbody2D>();
        BodyCollider = GetComponent<Collider2D>();
        Anim = GetComponentInChildren<Animator>();
        Sprite = GetComponentInChildren<SpriteRenderer>();

        if (Rb != null)
        {
            Rb.freezeRotation = true;
        }
    }

    protected override void OnStart()
    {
        base.OnStart();

        // Giữ state rỗng để không phá kiến trúc Entity/StateMachine hiện có.
        StateMachine.Initialize<_TestBossMoveState>();
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        // Physics-only: không tự flip, không tự move, không đọc input.
    }

    protected override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        // Physics-only: không set Rb.linearVelocity ở đây.
    }

    protected override void RegisterStates()
    {
        base.RegisterStates();

        // Register state no-op để code cũ vẫn chạy nhưng không đẩy Rigidbody2D.
        StateMachine.RegisterState(new _TestBossMoveState());
    }

    // Giữ hàm Flip nếu script khác đang gọi, nhưng Controller sẽ không tự gọi nữa.
    public void Flip()
    {
        IsFacingRight = !IsFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
