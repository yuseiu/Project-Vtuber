using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStatUpgrade", menuName = "Upgrade/StatsUpgradeSO")]
public class StatsUpgradeSO : ScriptableObject
{
    public string upgradeName;
    public Sprite icon;
    public StatType statType;
    public FunctionModify functionModify;
    public List<RarityAttributes> rarityAttributes;
}

[System.Serializable]
public class RarityAttributes
{
    public Rarity rarity;
    public float value;
    [TextArea(3, 3)]
    public string description;
}

[System.Serializable]
public class StatsUpgrade
{
    public string upgradeName;
    public StatType statType;
    public Sprite icon;
    public FunctionModify functionModify;

    // Chỉ 1 RarityAttribute đã random
    public RarityAttributes rarityAttributes;
}

