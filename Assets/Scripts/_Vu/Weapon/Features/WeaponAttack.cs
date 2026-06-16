using UnityEngine;

public class WeaponAttack : FeatureBase<WeaponController>
{
    [Header("Visual & Spawn")]
    [SerializeField] private GameObject[] slashEffectPrefabs;
    [SerializeField] private Transform attackPoint;

    [Header("Settings")]
    [SerializeField] private float slashRadius = 1.2f;
    [SerializeField] private float comboResetTime = 0.8f;
    [SerializeField] private int comboMax = 3;

    [SerializeField] private LayerMask interactableLayers;

    private int _comboIndex = 1;
    private float _lastAttackTime;

    public int ComboIndex => _comboIndex;
    public GameObject[] SlashPrefabs => slashEffectPrefabs;
    public Transform SlashSpawnCenter => attackPoint;
    public float SlashRadius => slashRadius;

    public override void UpdateFeature()
    {
        if (Owner.PlayerInputHandler == null) return;

        if (Owner.PlayerInputHandler.AttackTriggered)
        {
            Owner.PlayerInputHandler.ConsumeAttack();

            if (Time.time - _lastAttackTime > comboResetTime)
            {
                _comboIndex = 0;
            }

            _comboIndex++;
            if (_comboIndex > comboMax)
            {
                _comboIndex = 1;
            }

            _lastAttackTime = Time.time;

            Owner.StateMachine.ChangeState<WeaponAttackState>();
        }
    }

    public void SpawnSlash()
    {
        
        if (slashEffectPrefabs == null || slashEffectPrefabs.Length == 0) return;

        Vector3 center = attackPoint != null ? attackPoint.position : Owner.transform.position;
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(center, slashRadius, interactableLayers);

        Vector3 targetDirection = Owner.transform.right.normalized;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D collider in hitColliders)
        {
            if (collider.TryGetComponent(out IDamageable damageable))
            {
                float distance = Vector2.Distance(center, collider.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    targetDirection = (collider.transform.position - center).normalized;
                }
            }
        }

        
        Vector3 spawnPos = center + (targetDirection * slashRadius);

        
        int effectIndex = _comboIndex - 1;

        
        if (effectIndex >= 0 && effectIndex < slashEffectPrefabs.Length)
        {
            GameObject selectedPrefab = slashEffectPrefabs[effectIndex];

            if (selectedPrefab != null)
            {
                
                GameObject slash = Object.Instantiate(selectedPrefab, spawnPos, Quaternion.identity);
                slash.transform.right = targetDirection;
            }
        }

        
        foreach (Collider2D collider in hitColliders)
        {
            if (collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamaged(Owner.PlayerStats);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Vector3 center = attackPoint != null ? attackPoint.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, slashRadius);
    }
}