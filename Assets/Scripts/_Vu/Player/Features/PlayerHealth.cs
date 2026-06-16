using System;
using UnityEngine;


public class PlayerHealth : ObserverBase<PlayerController>
{
    public Vector2 HitDirection {  get; private set; }
    public int CurrentHealth { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action OnDead;

    protected override void OnStartObserver()
    {
        var stats = Owner.GetFeature<PlayerStats>();

        if (stats != null)
        {
            CurrentHealth = stats.MaxHealth;
            OnHealthChanged?.Invoke(CurrentHealth, stats.MaxHealth);
        }
    }

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        if (Owner.StateMachine.CurrentState is PlayerHurtState ||
            Owner.StateMachine.CurrentState is PlayerDieState)
            return;

        var stats = Owner.GetFeature<PlayerStats>();
        if (stats == null) return;

        float defense = stats.MaxDefense;
        float damageReductionPercent = defense / (defense + 100f);
        float calculatedDamage = damage * (1f - damageReductionPercent);
        int finalDamageReceived = Mathf.Max(1, Mathf.RoundToInt(calculatedDamage));

        HitDirection = ((Vector2)Owner.transform.position - attackerPosition).normalized;

        CurrentHealth = Mathf.Clamp(CurrentHealth - finalDamageReceived, 0, stats.MaxHealth);

        OnHealthChanged?.Invoke(CurrentHealth, stats.MaxHealth);

        if (CurrentHealth > 0)
        {
            Owner.StateMachine.ChangeState<PlayerHurtState>();
        }
        else
        {
            Owner.StateMachine.ChangeState<PlayerDieState>();
            OnDead?.Invoke();
        }
    }
}

