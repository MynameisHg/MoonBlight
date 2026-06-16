using UnityEngine;

/// <summary>
/// Dummy player dùng để test AI.
/// Physics-only: không đọc input, không tự di chuyển, không set velocity.
/// Vẫn giữ StateMachine để nhận Hurt animation khi bị weapon của Boss đánh trúng.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class _TestPlayerController : Entity<_TestPlayerController>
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
        StateMachine.Initialize<_TestPlayerIdleState>();
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        // Physics-only: không đọc input, không flip tự động, không đổi sang MoveState.
    }

    protected override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        // Physics-only: không set Rb.linearVelocity ở đây.
    }

    protected override void RegisterStates()
    {
        base.RegisterStates();

        StateMachine.RegisterState(new _TestPlayerIdleState());
        StateMachine.RegisterState(new _TestPlayerMoveState());
        StateMachine.RegisterState(new _TestPlayerHurtState());
    }

    public void Flip()
    {
        IsFacingRight = !IsFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
}
