public class WeaponAttackState : State<WeaponController>
{
    private bool _animationFinished;
    private WeaponAttack _attack;

    public override void Enter()
    {
        base.Enter();

        _animationFinished = false;
        _attack = Owner.GetFeature<WeaponAttack>();

        int combo = _attack != null ? _attack.ComboIndex : 1;

        Owner.Anim.speed = Owner.PlayerStats != null
            ? Owner.PlayerStats.MaxAttackSpeed
            : 1f;

        Owner.Anim.CrossFadeInFixedTime($"Attack{combo}", 0.05f);
    }

    public override void Exit()
    {
        base.Exit();

        Owner.Anim.speed = 1f;
    }

    public override void Update()
    {
        base.Update();

        if (_animationFinished)
        {
            StateMachine.ChangeState<WeaponIdleState>();
        }
    }

    public void SpawnSlash()
    {
        _attack?.SpawnSlash();
    }

    public void FinishAnimation()
    {
        _animationFinished = true;
    }
}