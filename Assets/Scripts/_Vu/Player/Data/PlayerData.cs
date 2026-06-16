using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Data/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("Stats")]
    public int baseHp = 100;
    public int baseDmg = 10;
    public float baseAtkSpd = 10f;
    public int baseDef = 10;
    public float baseCritChance = 10f;
    public float baseCritDmg = 100f;
    public float baseMoveSpd = 5f;
    
}

