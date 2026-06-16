using UnityEngine;

public class PlayerStats : FeatureBase<PlayerController>
{
    [SerializeField] private PlayerData playerData;
    public PlayerData Data => playerData; 


    private int bonusHp;
    private int bonusDmg;
    private float bonusAtkSpd;
    private int bonusDef;
    private float bonusCritChance;
    private float bonusCritDmg;
    private float bonusMoveSpd;

  
    public int MaxHealth => playerData != null ? playerData.baseHp + bonusHp : 100;
    public int MaxDamage => playerData != null ? playerData.baseDmg + bonusDmg : 10;
    public float MaxAttackSpeed => playerData != null ? playerData.baseAtkSpd + bonusAtkSpd : 10f;
    public int MaxDefense => playerData != null ? playerData.baseDef + bonusDef : 10;
    public float MaxCritChance => playerData != null ? playerData.baseCritChance + bonusCritChance : 10f;
    public float MaxCritDamage => playerData != null ? playerData.baseCritDmg + bonusCritDmg : 100f;
    public float MaxMoveSpeed => playerData != null ? playerData.baseMoveSpd + bonusMoveSpd : 5f;



    public void UpgradeHp(int amount) => bonusHp += amount;
    public void UpgradeDamage(int amount) => bonusDmg += amount;
    public void UpgradeAttackSpeed(float amount) => bonusAtkSpd += amount;
    public void UpgradeDefense(int amount) => bonusDef += amount;
    public void UpgradeCritChance(float amount) => bonusCritChance += amount;
    public void UpgradeCritDamage(float amount) => bonusCritDmg += amount;
    public void UpgradeSpeed(float amount) => bonusMoveSpd += amount;


    public void ResetStats()
    {
        bonusHp = 0;
        bonusDmg = 0;
        bonusAtkSpd = 0f;
        bonusDef = 0;
        bonusCritChance = 0f;
        bonusCritDmg = 0f;
        bonusMoveSpd = 0f;
    }

    public (int finalDamage, bool isCrit) GetAttackDamageResult()
    {
        int baseDamage = MaxDamage;
        bool isCrit = false;

        float roll = Random.Range(0f, 100f);

        if (roll <= MaxCritChance)
        {
            isCrit = true;
            float critMultiplier = MaxCritDamage / 100f;
            baseDamage = Mathf.RoundToInt(baseDamage * critMultiplier);
        }

        return (baseDamage, isCrit);
    }
}