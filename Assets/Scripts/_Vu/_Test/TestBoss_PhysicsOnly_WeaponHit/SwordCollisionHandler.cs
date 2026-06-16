using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gắn script này lên object vũ khí/hitbox của Boss.
/// Yêu cầu: Collider2D của vũ khí bật IsTrigger.
/// Khi chạm Player, script sẽ gọi _TestPlayerHurt.TakeDamage(damage)
/// và có thể đẩy Player bằng Rigidbody2D.AddForce.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class SwordCollisionHandler : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;
    public LayerMask playerLayer;
    public float hitCooldown = 0.35f;

    [Header("Physics Impact")]
    public bool applyKnockback = true;
    public float knockbackForce = 6f;
    public Vector2 extraKnockbackDirection = Vector2.zero;

    [Header("Debug")]
    public bool logHit = true;
    public bool logWarnings = true;

    private Collider2D _hitbox;
    private readonly Dictionary<_TestPlayerController, float> _lastHitTimeByPlayer = new Dictionary<_TestPlayerController, float>();

    private void Awake()
    {
        _hitbox = GetComponent<Collider2D>();
        _hitbox.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryHitPlayer(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryHitPlayer(collision);
    }

    private void TryHitPlayer(Collider2D collision)
    {
        if (!IsInPlayerLayer(collision.gameObject.layer)) return;

        // Quan trọng: dùng GetComponentInParent để vẫn trúng nếu Collider nằm ở child của Player.
        _TestPlayerController playerController = collision.GetComponentInParent<_TestPlayerController>();
        if (playerController == null)
        {
            if (logWarnings)
            {
                Debug.LogWarning($"Sword chạm {collision.name} nhưng không tìm thấy _TestPlayerController ở parent.", collision.gameObject);
            }
            return;
        }

        if (!CanHit(playerController)) return;
        _lastHitTimeByPlayer[playerController] = Time.time;

        // Ưu tiên Feature system, fallback sang Component để tránh trường hợp GetFeature trả null.
        _TestPlayerHurt hurtFeature = playerController.GetFeature<_TestPlayerHurt>();
        if (hurtFeature == null)
        {
            hurtFeature = playerController.GetComponentInChildren<_TestPlayerHurt>();
        }
        if (hurtFeature == null)
        {
            hurtFeature = playerController.GetComponentInParent<_TestPlayerHurt>();
        }

        if (hurtFeature != null)
        {
            hurtFeature.TakeDamage(damage);
        }
        else if (logWarnings)
        {
            Debug.LogWarning($"Sword hit {playerController.name} nhưng Player không có _TestPlayerHurt, nên HurtState không thể chạy.", playerController.gameObject);
        }

        if (applyKnockback && playerController.Rb != null)
        {
            Vector2 knockbackDirection = GetKnockbackDirection(playerController.transform);
            playerController.Rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }

        if (logHit)
        {
            Debug.Log($"Boss weapon hit {playerController.name}, damage = {damage}", playerController.gameObject);
        }
    }

    private bool IsInPlayerLayer(int layer)
    {
        // Nếu playerLayer chưa set trong Inspector, cho qua để dễ test nhanh.
        if (playerLayer.value == 0) return true;
        return (playerLayer.value & (1 << layer)) != 0;
    }

    private bool CanHit(_TestPlayerController playerController)
    {
        if (!_lastHitTimeByPlayer.TryGetValue(playerController, out float lastHitTime))
        {
            return true;
        }

        return Time.time - lastHitTime >= hitCooldown;
    }

    private Vector2 GetKnockbackDirection(Transform playerTransform)
    {
        Vector2 direction = playerTransform.position - transform.position;

        if (extraKnockbackDirection != Vector2.zero)
        {
            direction += extraKnockbackDirection;
        }

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.right;
        }

        return direction.normalized;
    }
}
