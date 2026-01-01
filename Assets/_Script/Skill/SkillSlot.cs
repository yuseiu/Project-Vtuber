using UnityEngine;

[System.Serializable]
public class SkillSlot
{
    public SkillData presetSkill;   // skill đặt sẵn từ Inspector
    public SkillRuntimeData runtime;
    private float cooldownTimer;

    public bool IsReady => cooldownTimer <= 0f;
    public float RemainingCooldown => Mathf.Max(0f, cooldownTimer);

    public float RemainingCooldownPercent =>
        runtime != null && runtime.runtimeStats.cooldown > 0f
        ? cooldownTimer / runtime.runtimeStats.cooldown
        : 0f;
    public System.Action<SkillSlot> OnSkillChanged;
    public bool HasSkill => runtime != null && runtime.baseData != null;

    // Gán skill vào slot
    public void SetSkill(SkillData skillData)
    {
        runtime = new SkillRuntimeData(skillData);
        OnSkillChanged?.Invoke(this); // 🔥 báo cho UI
    }

    // Lên level skill
    public void LevelUp()
    {
        runtime?.LevelUp();
        OnSkillChanged?.Invoke(this); // 🔥 báo cho UI
    }

    // Update cooldown mỗi frame
    public void TickCooldown(float delta)
    {
        if (cooldownTimer > 0)
            cooldownTimer -= delta;
    }

    // Reset cooldown theo runtimeStats
    public void ResetCooldown(GameObject caster)
    {
        float multiplier = 1f;

        PlayerStat stats = caster.GetComponent<PlayerStat>();
        if (stats != null)
            multiplier = stats.GetCooldownMultiplier();

        cooldownTimer = runtime.runtimeStats.cooldown * multiplier;
    }

    // Kích hoạt skill
    public void Activate(GameObject caster, Vector2 aim)
    {
        if (runtime == null || !IsReady)
            return;

        GameObject behaviorObj = SkillPool.Instance.GetBehavior(runtime.baseData);
        behaviorObj.SetActive(true);

        SkillBehavior sb = behaviorObj.GetComponent<SkillBehavior>();
        sb.Setup(runtime, caster, aim);

        ResetCooldown(caster);
    }
}
