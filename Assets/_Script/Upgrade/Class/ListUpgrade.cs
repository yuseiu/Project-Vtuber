using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class ListUpgrade
{
    public PackStatUpgrade statUpgrades;
    public PackSkillUpgrade skillUpgrades;

    // -----------------------------
    // Random Stat Upgrade
    // -----------------------------
    public StatsUpgrade GetRandomStatUpgradeByRarity()
    {
        if (statUpgrades == null || statUpgrades.packUpgrade == null || statUpgrades.packUpgrade.Count == 0)
        {
            Debug.LogWarning("⚠️ Không có StatUpgrade nào!");
            return null;
        }

        // Random statType
        StatType chosenType = (StatType)Random.Range(0, System.Enum.GetValues(typeof(StatType)).Length);

        // Lấy danh sách SO có statType tương ứng
        var matchingSO = statUpgrades.packUpgrade.Where(s => s.statType == chosenType).ToList();
        if (matchingSO.Count == 0)
        {
            //Debug.LogWarning($"⚠️ Không có StatsUpgradeSO cho StatType = {chosenType}");
            return null;
        }

        // Random rarity
        Rarity rarity = GetRandomRarity();

        // Tìm tất cả SO có rarity phù hợp
        var candidates = new List<(StatsUpgradeSO so, RarityAttributes attr)>();

        foreach (var so in matchingSO)
        {
            foreach (var attr in so.rarityAttributes)
            {
                if (attr.rarity == rarity)
                {
                    candidates.Add((so, attr));
                }
            }
        }

        // Fallback Common
        if (candidates.Count == 0)
        {
            foreach (var so in matchingSO)
            {
                foreach (var attr in so.rarityAttributes)
                {
                    if (attr.rarity == Rarity.Common)
                    {
                        candidates.Add((so, attr));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                Debug.LogWarning($"⚠️ Không có rarity {rarity} hoặc Common cho StatType {chosenType}");
                return null;
            }
        }

        // Random chọn 1 pair
        var chosenPair = candidates[Random.Range(0, candidates.Count)];

        // Tạo StatsUpgrade runtime
        StatsUpgrade runtimeUpgrade = new StatsUpgrade
        {
            upgradeName = chosenPair.so.upgradeName,
            statType = chosenPair.so.statType,
            icon = chosenPair.so.icon,
            functionModify = chosenPair.so.functionModify,
            rarityAttributes = chosenPair.attr
        };

        return runtimeUpgrade;
    }
    public SkillUpgradeRuntime GetRandomSkillUpgrade()
    {
        if (skillUpgrades == null || skillUpgrades.packUpgrade.Count == 0)
            return null;

        SkillUpgradeSO so =
            skillUpgrades.packUpgrade[Random.Range(0, skillUpgrades.packUpgrade.Count)];

        SkillData skillData = so.skillData;

        bool hasSkill = SkillManager.Instance.skillSlots
            .Exists(s => s.runtime != null && s.runtime.baseData == skillData);

        // ------------------------
        // FIRST TIME: nhận skill
        // ------------------------
        if (!hasSkill)
        {
            return new SkillUpgradeRuntime
            {
                skillData = skillData,
                isNewSkill = true
            };
        }

        // ------------------------
        // ALREADY OWNED
        // ------------------------
        SkillUpgradeType type =
            (SkillUpgradeType)Random.Range(
                0,
                System.Enum.GetValues(typeof(SkillUpgradeType)).Length
            );

        // ========================
        // LEVEL UP
        // ========================
        if (type == SkillUpgradeType.LevelUp)
        {
            // 🔴 CHECK MAX LEVEL Ở ĐÂY
            SkillSlot slot = SkillManager.Instance.skillSlots
                .Find(s => s.runtime != null && s.runtime.baseData == skillData);

            if (slot != null &&
                slot.runtime.level >= skillData.skillStatsLevel.ListSkillLevel.Count + 1)
            {
                // ❌ đã max level → không cho random LevelUp
                return null;
            }

            return new SkillUpgradeRuntime
            {
                skillData = skillData,
                upgradeType = SkillUpgradeType.LevelUp,
                isNewSkill = false
            };
        }

        // ========================
        // STAT SKILL
        // ========================
        if (so.skillType == SkillType.Projectile && so.ProjectileUpgrade.Count > 0)
        {
            ProjectileUpgrade proj =
                so.ProjectileUpgrade[Random.Range(0, so.ProjectileUpgrade.Count)];

            return new SkillUpgradeRuntime
            {
                skillData = skillData,
                upgradeType = SkillUpgradeType.StatSkillType,
                projectileStat = proj.projectile,
                value = proj.value,
                isNewSkill = false
            };
        }

        return null;
    }


    private Rarity GetRandomRarity()
    {
        float roll = Random.value;

        if (roll < 0.40f) return Rarity.Common;
        else if (roll < 0.65f) return Rarity.Uncommon;
        else if (roll < 0.80f) return Rarity.Rare;
        else if (roll < 0.90f) return Rarity.Epic;
        else if (roll < 0.97f) return Rarity.Legendary;
        else return Rarity.Mythical;
    }
}
