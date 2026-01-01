using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skill System/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("Information")]
    public string skillName;
    public Sprite icon;
    public SkillType skillType;
    [TextArea(6, 6)]
    public string Description;
    [Header("References")]          // Prefab của kỹ năng (đạn, vùng nổ, summon...)
    public GameObject projectilePrefab;
    public GameObject behaviorPrefab;
    public float spawnOffset;
    [Header("Stats")]
    public SkillBaseStats skillStats;
    [Header("Special Stats")]
    public SkillProjectileStats skillProjectileStats;
    public SkillStatsLevel skillStatsLevel;
}
[System.Serializable]
public class SkillStatsLevel
{
    [Header("Skill Level")]
    public List<SkillBaseStats> ListSkillLevel;
}
[System.Serializable]
public class SkillProjectileStats
{
    public float projectileCount = 1;
    public float spreadAngle = 45f;   // hình quạt
    public bool shootCircle = false;  // nếu true → bắn vòng tròn
}

[System.Serializable]
public class SkillBaseStats
{
    public float damage;
    public float cooldown;
    public float speed;
    public float duration;
    public float size;
    public bool push = false;
}