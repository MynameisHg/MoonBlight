using UnityEngine;


public abstract class State<T>
{
    protected T Owner { get; private set; }
    protected StateMachine<T> StateMachine { get; private set; }
    protected float EnterTime { get; private set; }
    protected float ElapsedTime => Time.time - EnterTime;

    public virtual void Init(T owner, StateMachine<T> stateMachine)
    {
        Owner = owner;
        StateMachine = stateMachine;
    }

    public virtual void Enter() => EnterTime = Time.time;
    public virtual void Enter(object payload) => Enter();
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }
}

