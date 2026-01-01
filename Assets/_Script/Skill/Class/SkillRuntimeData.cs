[System.Serializable]
public class SkillRuntimeData
{
    public SkillData baseData;          // trỏ về SO
    public int level = 1;               // level hiện tại
    public SkillBaseStats runtimeStats;     // stat đã cộng dồn
    public SkillProjectileStats runtimProjectileStats;
    public SkillRuntimeData(SkillData data)
    {
        baseData = data;
        runtimeStats = new SkillBaseStats();
        runtimProjectileStats = new SkillProjectileStats();
        // khởi tạo = stat base
        InitializeStats(data.skillStats);
        if(baseData.skillType == SkillType.Projectile)
        {
            InitializeSkillProjectileStats(data.skillProjectileStats);
        }
    }

    public void LevelUp()
    {
        if (level -1 >= baseData.skillStatsLevel.ListSkillLevel.Count)
            return;

        level++;

        AddStats(baseData.skillStatsLevel.ListSkillLevel[level-2]);
    }

    void InitializeStats(SkillBaseStats stat)
    {
        runtimeStats.damage = stat.damage;
        runtimeStats.cooldown = stat.cooldown;
        runtimeStats.speed = stat.speed;
        runtimeStats.duration = stat.duration;
        runtimeStats.size = stat.size;
        runtimeStats.push = stat.push;
    }
    void AddStats(SkillBaseStats stat)
    {
        runtimeStats.damage += stat.damage;
        runtimeStats.cooldown += stat.cooldown;
        runtimeStats.speed += stat.speed;
        runtimeStats.duration += stat.duration;
        runtimeStats.size += stat.size;
    }
    void InitializeSkillProjectileStats(SkillProjectileStats stat)
    {
        runtimProjectileStats.projectileCount = stat.projectileCount;
        runtimProjectileStats.spreadAngle = stat.spreadAngle;
        runtimProjectileStats.shootCircle = stat.shootCircle;
    }

    public void ModifyStatSkillProjectile(StatProjectile stat, float value)
    {
        switch (stat)
        {
            case StatProjectile.projectile:
                runtimProjectileStats.projectileCount += value;
                if (runtimProjectileStats.projectileCount < 1)
                    runtimProjectileStats.projectileCount = 1;
                break;

            case StatProjectile.size:
                runtimeStats.size += value;
                break;
        }

        //Debug.Log($"Đã tăng {stat} thêm {value}");
    }
    public void ActivePush()
    {
        runtimeStats.push = true;
    }
}
