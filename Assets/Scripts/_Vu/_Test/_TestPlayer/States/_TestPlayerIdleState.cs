using UnityEngine;

/// <summary>
/// IdleState rỗng cho dummy player test AI.
/// Không tự chuyển sang MoveState, không set velocity.
/// </summary>
public class _TestPlayerIdleState : State<_TestPlayerController>
{
    public override void Enter()
    {
        base.Enter();

        if (Owner.Anim != null)
        {
            Owner.Anim.CrossFadeInFixedTime("Idle", 0.1f);
        }
    }
}
