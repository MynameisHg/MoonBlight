using UnityEngine;

/// <summary>
/// HurtState chỉ chạy animation Hurt trong một khoảng ngắn rồi quay lại Idle.
/// Không set velocity về zero để Player vẫn là body physics-only.
/// </summary>
public class _TestPlayerHurtState : State<_TestPlayerController>
{
    [SerializeField] private float hurtDuration = 0.3f;
    private float _timer;

    public override void Enter()
    {
        base.Enter();

        _timer = hurtDuration;

        if (Owner.Anim != null)
        {
            Owner.Anim.CrossFadeInFixedTime("Hurt", 0.05f);
        }
        else
        {
            Debug.LogWarning("Player không có Animator nên không thể chạy animation Hurt.", Owner.gameObject);
        }
    }

    public override void Update()
    {
        base.Update();

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        StateMachine.ChangeState<_TestPlayerIdleState>();
    }
}
