using UnityEngine;

/// <summary>
/// Script nhỏ để bật/tắt hitbox vũ khí của Boss khi test hoặc khi animation gọi event.
/// Có thể không dùng nếu weapon luôn active.
/// </summary>
public class _TesBossAttack : MonoBehaviour
{
    [SerializeField] private SwordCollisionHandler weaponHitbox;

    private void Awake()
    {
        if (weaponHitbox == null)
        {
            weaponHitbox = GetComponentInChildren<SwordCollisionHandler>(true);
        }
    }

    public void EnableWeaponHitbox()
    {
        SetWeaponHitboxActive(true);
    }

    public void DisableWeaponHitbox()
    {
        SetWeaponHitboxActive(false);
    }

    public void SetWeaponHitboxActive(bool active)
    {
        if (weaponHitbox == null) return;
        weaponHitbox.gameObject.SetActive(active);
    }
}
