using UnityEngine;


public class WeaponIdleState : State<WeaponController>
{
    public override void Enter()
    {
        base.Enter();
        Owner.Anim.CrossFadeInFixedTime("Idle",0.1f);
    }

    public override void Update()
    {
        base.Update();
        if (Owner.PlayerInputHandler.AttackTriggered)
        {
            Owner.PlayerInputHandler.ConsumeAttack();

            StateMachine.ChangeState<WeaponAttackState>();
        }
    }
}

