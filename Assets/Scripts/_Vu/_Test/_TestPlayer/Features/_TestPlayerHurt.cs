using System;
using UnityEngine;

/// <summary>
/// Health đơn giản cho dummy player test AI.
/// Khi nhận damage sẽ đổi sang HurtState để chạy animation Hurt,
/// nhưng không can thiệp velocity/Rigidbody2D nên vẫn giữ physics-only.
/// </summary>
public class _TestPlayerHurt : FeatureBase<_TestPlayerController>
{
    public event Action OnDamageReceived;
    public event Action OnDeath;

    public int maxHp = 100;
    public int hp = 100;

    [Header("Debug")]
    public bool logDamage = true;

    public bool IsDead => hp <= 0;

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        damage = Mathf.Max(0, damage);
        hp = Mathf.Max(0, hp - damage);

        if (logDamage)
        {
            Debug.Log($"Player nhận damage = {damage}, hp còn = {hp}", Owner != null ? Owner.gameObject : gameObject);
        }

        OnDamageReceived?.Invoke();

        if (hp > 0)
        {
            // Đây là dòng quan trọng để HurtState thật sự chạy.
            if (Owner != null && Owner.StateMachine != null)
            {
                Owner.StateMachine.ChangeState<_TestPlayerHurtState>();
            }
            else
            {
                Debug.LogWarning("_TestPlayerHurt không có Owner/StateMachine. Hãy bảo đảm script này nằm trên Player Entity hoặc được Feature system register đúng.", gameObject);
            }
        }
        else
        {
            Debug.Log("Test Player đã chết!", Owner != null ? Owner.gameObject : gameObject);
            OnDeath?.Invoke();
        }
    }

    public void ResetHp()
    {
        hp = maxHp;
    }
}
