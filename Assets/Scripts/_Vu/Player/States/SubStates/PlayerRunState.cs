using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;


public class PlayerRunState : State<PlayerController>
{
    public override void Enter()
    {
        if (Owner.GetFeature<PlayerMovement>() == null) return;
        base.Enter();
        Owner.Anim.CrossFadeInFixedTime("Run", 0.1f);
    }

    public override void Update()
    {
        if (Owner.GetFeature<PlayerMovement>() == null) return;
        base.Update();
        Vector2 input = Owner.PlayerInputHandler.MoveInput;
        if (input == Vector2.zero) 
        {
            StateMachine.ChangeState<PlayerIdleState>();
        }

        var stats = Owner.GetFeature<PlayerStats>();
        float moveSpeed = stats != null ? stats.MaxMoveSpeed : 5f;
        Owner.GetFeature<PlayerMovement>()?.SetMovement(input, moveSpeed);
    }

    public override void FixedUpdate()
    {
        if (Owner.GetFeature<PlayerMovement>() == null) return;
        base.FixedUpdate();
        CheckIfShouldFlip();
    }

    private void CheckIfShouldFlip()
    {
        if (Owner.PlayerInputHandler == null) return;

        float moveInputX = Owner.PlayerInputHandler.MoveInput.x;

        if (moveInputX != 0)
        {
            if (moveInputX > 0 && !Owner.IsFacingRight)
            {
                Flip();
            }

            else if (moveInputX < 0 && Owner.IsFacingRight)
            {
                Flip();
            }
        }
    }
    public void Flip()
    {
        if (StateMachine.CurrentState is PlayerHurtState || StateMachine.CurrentState is PlayerDieState)
        {
            return;
        }
        Owner.IsFacingRight = !Owner.IsFacingRight;

        Vector3 scale = Owner.transform.localScale;
        scale.x *= -1;
        Owner.transform.localScale = scale;
    }
}
