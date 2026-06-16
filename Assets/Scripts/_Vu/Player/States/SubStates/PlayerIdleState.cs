using UnityEngine;

public class PlayerIdleState : State<PlayerController>
{
    public override void Enter()
    {
        base.Enter();

        Owner.Anim.CrossFadeInFixedTime("Idle", 0.1f);
        Owner.GetFeature<PlayerMovement>()?.SetMovement(Vector2.zero, 0f);
    }

    public override void Update()
    {
        base.Update();

        Vector2 input = Owner.PlayerInputHandler.MoveInput;

        if (input != Vector2.zero)
        {
            StateMachine.ChangeState<PlayerRunState>();
        }
    }
}