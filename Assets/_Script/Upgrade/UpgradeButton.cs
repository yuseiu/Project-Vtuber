using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeButton : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    // Runtime data
    private UpgradeTag upgradeTag;
    private StatsUpgrade statUpgrade;
    private SkillUpgradeRuntime skillUpgrade;

    // =========================
    // SET DATA
    // =========================

    public void SetStatData(StatsUpgrade data)
    {
        if (data == null || data.rarityAttributes == null)
        {
            ResetButton();
            return;
        }

        upgradeTag = UpgradeTag.Stats;
        statUpgrade = data;
        skillUpgrade = null;

        icon.sprite = data.icon;
        FormatStatText(data);
    }

    public void SetSkillData(SkillUpgradeRuntime data)
    {
        if (data == null || data.skillData == null)
        {
            ResetButton();
            return;
        }

        upgradeTag = UpgradeTag.Skills;
        skillUpgrade = data;
        statUpgrade = null;

        icon.sprite = data.skillData.icon;

        // -------- FIRST TIME SKILL --------
        if (data.isNewSkill)
        {
            titleText.text = $"{data.skillData.skillName}\n(New Skill)";
            descriptionText.text = data.skillData.Description;
            return;
        }

        // -------- LEVEL UP --------
        if (data.upgradeType == SkillUpgradeType.LevelUp)
        {
            titleText.text = $"{data.skillData.skillName}\n(Level Up)";

            SkillSlot slot = SkillManager.Instance.skillSlots.Find(
                s => s.runtime != null && s.runtime.baseData == data.skillData
            );

            if (slot != null)
            {
                descriptionText.text =
                    BuildLevelUpDescription(slot.runtime, data.skillData);
            }
            else
            {
                descriptionText.text = "Tăng cấp kỹ năng";
            }

            return;
        }

        // -------- STAT SKILL --------
        titleText.text = $"{data.skillData.skillName}\n(Upgrade)";
        descriptionText.text = $"Increase by {data.value} {data.projectileStat}";
    }

    // =========================
    // CLICK
    // =========================

    public void OnClick()
    {
        if (upgradeTag == UpgradeTag.Stats && statUpgrade != null)
        {
            ApplyStatUpgrade();
        }
        else if (upgradeTag == UpgradeTag.Skills && skillUpgrade != null)
        {
            ApplySkillUpgrade();
        }

        UpgradeManager.Instance.HideUpgrade();
    }

    // =========================
    // APPLY
    // =========================

    private void ApplyStatUpgrade()
    {
        var attr = statUpgrade.rarityAttributes;

        if (statUpgrade.functionModify == FunctionModify.ModifyStatsPlayer)
        {
            Function.Instance.ModifyStatsPlayer(
                statUpgrade.statType,
                attr.value
            );
        }
    }

    private void ApplySkillUpgrade()
    {
        // -------- FIRST TIME: EQUIP SKILL --------
        if (skillUpgrade.isNewSkill)
        {
            SkillManager.Instance.EquipSkill(skillUpgrade.skillData);
            return;
        }

        // Find skill slot
        SkillSlot slot = SkillManager.Instance.skillSlots.Find(
            s => s.runtime != null && s.runtime.baseData == skillUpgrade.skillData
        );

        if (slot == null)
            return;

        // -------- LEVEL UP --------
        if (skillUpgrade.upgradeType == SkillUpgradeType.LevelUp)
        {
            slot.LevelUp();
            return;
        }

        // -------- STAT SKILL --------
        slot.runtime.ModifyStatSkillProjectile(
            skillUpgrade.projectileStat,
            skillUpgrade.value
        );
    }

    // =========================
    // UI HELPERS
    // =========================

    public void ResetButton()
    {
        upgradeTag = UpgradeTag.None;
        statUpgrade = null;
        skillUpgrade = null;

        icon.sprite = null;
        titleText.text = "";
        descriptionText.text = "";
    }

    private void FormatStatText(StatsUpgrade data)
    {
        var attr = data.rarityAttributes;

        string rarityColor = attr.rarity switch
        {
            Rarity.Common => "#90EE90",
            Rarity.Uncommon => "#2ECC71",
            Rarity.Rare => "#0050FF",
            Rarity.Epic => "#B84DFF",
            Rarity.Legendary => "#FF9A00",
            Rarity.Mythical => "#FF3B3B",
            _ => "#FFFFFF"
        };

        titleText.text =
            $"<color={rarityColor}>{data.upgradeName}\n({attr.rarity})</color>";

        descriptionText.text =
            $"<color={rarityColor}>{attr.description}</color>";
    }
    string BuildLevelUpDescription(SkillRuntimeData runtime, SkillData data)
    {
        int nextLevelIndex = runtime.level - 1;

        if (nextLevelIndex >= data.skillStatsLevel.ListSkillLevel.Count)
            return "Đã đạt cấp tối đa";

        SkillBaseStats bonus = data.skillStatsLevel.ListSkillLevel[nextLevelIndex];
        SkillBaseStats cur = runtime.runtimeStats;

        System.Text.StringBuilder sb = new();
        sb.AppendLine("Tăng cấp kỹ năng");

        void AddLine(string name, float current, float bonusValue)
        {
            if (bonusValue == 0) return;

            float finalValue = current + bonusValue;
            string sign = bonusValue >= 0 ? "+" : "-";
            float absBonus = Mathf.Abs(bonusValue);

            sb.AppendLine(
                $"{name}: {current:0.##} " +
                $"<color=#00FF7F>{sign} {absBonus:0.##}</color> " +
                $"→ {finalValue:0.##}"
            );
        }

        AddLine("Damage", cur.damage, bonus.damage);
        AddLine("Cooldown", cur.cooldown, bonus.cooldown);
        AddLine("Speed", cur.speed, bonus.speed);
        AddLine("Duration", cur.duration, bonus.duration);
        AddLine("Size", cur.size, bonus.size);

        return sb.ToString();
    }

}
