using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillUpgrade", menuName = "Upgrade/SkillUpgradeSO")]
public class SkillUpgradeSO : ScriptableObject
{
    public SkillUpgrade skillUpgrade;
    public SkillType skillType;
    public SkillData skillData;
    public List<ProjectileUpgrade> ProjectileUpgrade;
}

[System.Serializable]
public class ProjectileUpgrade
{
    public StatProjectile projectile;
    public float value;
}

public enum SkillUpgradeType
{
    LevelUp,
    StatSkillType
}
public enum StatProjectile
{
    projectile,
    size,
    push
}
[System.Serializable]
public class SkillUpgradeRuntime
{
    public SkillData skillData;
    public SkillUpgradeType upgradeType;

    // Chỉ dùng khi upgrade stat
    public StatProjectile projectileStat;
    public float value;

    // Flag cho lần đầu nhận skill
    public bool isNewSkill;
}
