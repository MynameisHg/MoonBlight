using UnityEngine;


public class PlayerHurtState : State<PlayerController>
{
    private float knockbackDuration = 0.4f;
    private float knockbackSpeed = 2f;
    private float hurtStartTime;
    public override void Enter()
    {
        base.Enter();
        Owner.Anim.CrossFadeInFixedTime("Hurt", 0.1f);
        hurtStartTime = Time.time;
         
    }

    public override void Exit()
    {
        base.Exit();
        Owner.GetFeature<PlayerMovement>()?.SetMovement(Vector2.zero, 0f);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        Owner.Rb.linearVelocity = Owner.GetFeature<PlayerHealth>().HitDirection * knockbackSpeed;
    }

    public override void Update()
    {
        base.Update();
        if (Time.time >= hurtStartTime + knockbackDuration)
        {
            Vector2 input = Owner.PlayerInputHandler.MoveInput;

            if (input != Vector2.zero)
            {
                StateMachine.ChangeState<PlayerRunState>();
            }
            else
            {
                StateMachine.ChangeState<PlayerIdleState>();
            }
        }
    }
}

