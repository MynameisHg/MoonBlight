using System;
using System.Collections.Generic;


public sealed class StateMachine<T>
{
    public T Owner { get; }
    public State<T> CurrentState { get; private set; }

    private readonly Dictionary<Type, State<T>> states = new();
    private bool isInitialized;
    private bool isTransitioning;

    public StateMachine(T owner)
    {
        Owner = owner;
    }

    public void RegisterState(State<T> state)
    {
        if (state == null)
            throw new ArgumentNullException(nameof(state));

        state.Init(Owner, this);
        states[state.GetType()] = state;
    }

    public void Initialize<TState>() where TState : State<T>
    {
        if (isInitialized)
            throw new InvalidOperationException($"{nameof(StateMachine<T>)} is already initialized.");

        CurrentState = GetRegisteredState<TState>();
        CurrentState.Enter();
        isInitialized = true;
    }

    public void ChangeState<TState>() where TState : State<T>
    {
        EnsureCanTransition();
        ChangeState(GetRegisteredState<TState>(), null);
    }

    public void ChangeState<TState>(object payload) where TState : State<T>
    {
        EnsureCanTransition();
        ChangeState(GetRegisteredState<TState>(), payload);
    }

    private void ChangeState(State<T> nextState, object payload)
    {
        if (ReferenceEquals(CurrentState, nextState))
            return;

        isTransitioning = true;
        try
        {
            CurrentState?.Exit();
            CurrentState = nextState;
            if (payload != null)
                CurrentState.Enter(payload);
            else
                CurrentState.Enter();
            isInitialized = true;
        }
        finally
        {
            isTransitioning = false;
        }
    }

    private void EnsureCanTransition()
    {
        if (isTransitioning)
            throw new InvalidOperationException("Cannot change state while another transition is running.");
    }

    private State<T> GetRegisteredState<TState>() where TState : State<T>
    {
        var type = typeof(TState);

        if (states.TryGetValue(type, out var state))
            return state;

        throw new InvalidOperationException($"{type.Name} has not been registered.");
    }

    public void Update() => CurrentState?.Update();
    public void FixedUpdate() => CurrentState?.FixedUpdate();
}

