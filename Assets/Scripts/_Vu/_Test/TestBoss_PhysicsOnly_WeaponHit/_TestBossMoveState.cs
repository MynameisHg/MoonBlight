using UnityEngine;

/// <summary>
/// State rỗng cho dummy boss test.
/// Không tự gọi movement, không set velocity.
/// </summary>
public class _TestBossMoveState : State<_TestBossController>
{
    public override void Enter()
    {
        base.Enter();

        if (Owner.Anim != null)
        {
            Owner.Anim.CrossFadeInFixedTime("Idle", 0.1f);
        }
    }

    public override void Update()
    {
        base.Update();
        // Physics-only: Boss đứng yên, chỉ physics/weapon tương tác với Player.
    }
}
