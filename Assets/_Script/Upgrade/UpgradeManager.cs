using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    [Header("UI References")]
    public GameObject upgradePanel;
    public Transform upgradeContainer;
    public UpgradeButton upgradeButtonPrefab;

    [Header("Upgrade Data")]
    public ListUpgrade upgradeLists;  // chứa 2 list upgrade
    public int numberOfChoices = 3;

    private bool hasClearedButtons = false;
    public List<UpgradeButton> currentButtons = new List<UpgradeButton>();

    void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        upgradePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            ShowUpgrade();
        }
    }

    public void ShowUpgrade()
    {
        if (!hasClearedButtons) 
        { 
            foreach (Transform child in upgradeContainer) 
            { 
                Destroy(child.gameObject); 
            } 
            hasClearedButtons = true; 
        }
        upgradePanel.SetActive(true);
        Time.timeScale = 0f;

        while (currentButtons.Count < numberOfChoices)
        {
            var btn = Instantiate(upgradeButtonPrefab, upgradeContainer);
            currentButtons.Add(btn);
        }

        var upgradesToShow = GetRandomUpgrades(numberOfChoices);

        for (int i = 0; i < currentButtons.Count; i++)
        {
            if (i >= upgradesToShow.Count)
            {
                currentButtons[i].ResetButton();
                continue;
            }

            UpgradeChoice choice = upgradesToShow[i];

            if (choice.tag == UpgradeTag.Stats)
            {
                currentButtons[i].SetStatData(choice.statUpgrade);
            }
            else
            {
                currentButtons[i].SetSkillData(choice.skillUpgrade);
            }
        }
    }

    public void HideUpgrade()
    {
        upgradePanel.SetActive(false);
        // 🔥 Resume game
        Time.timeScale = 1f;
    }

    public void OnUpgradeSelected(StatsUpgrade chosenUpgrade)
    {
        Debug.Log($"Player chose upgrade: {chosenUpgrade.upgradeName}");
        HideUpgrade();
    }

    private UpgradeTag GetRandomUpgradeTag()
    {
        // ví dụ: 60% stat – 40% skill
        return Random.value < 0.6f ? UpgradeTag.Stats : UpgradeTag.Skills;
    }

    private List<UpgradeChoice> GetRandomUpgrades(int numberOfChoices)
    {
        List<UpgradeChoice> result = new List<UpgradeChoice>();

        HashSet<Rarity> usedStatRarities = new HashSet<Rarity>();

        // Track skill upgrade đã xuất hiện
        HashSet<string> usedSkillKeys = new HashSet<string>();

        int safety = 0;

        while (result.Count < numberOfChoices && safety < 50)
        {
            safety++;

            UpgradeTag tag = GetRandomUpgradeTag();

            // =====================
            // STAT UPGRADE
            // =====================
            if (tag == UpgradeTag.Stats && upgradeLists.statUpgrades != null)
            {
                StatsUpgrade stat = upgradeLists.GetRandomStatUpgradeByRarity();
                if (stat == null) continue;

                Rarity rarity = stat.rarityAttributes.rarity;

                // ❌ trùng rarity → bỏ
                if (usedStatRarities.Contains(rarity))
                    continue;

                usedStatRarities.Add(rarity);

                result.Add(new UpgradeChoice
                {
                    tag = UpgradeTag.Stats,
                    statUpgrade = stat
                });
            }
            // =====================
            // SKILL UPGRADE
            // =====================
            else if(tag == UpgradeTag.Skills && upgradeLists.skillUpgrades != null)
            {
                SkillUpgradeRuntime skill = upgradeLists.GetRandomSkillUpgrade();
                if (skill == null) continue;

                string skillKey = GetSkillUpgradeKey(skill);

                // ❌ upgrade skill đã xuất hiện
                if (usedSkillKeys.Contains(skillKey))
                    continue;

                usedSkillKeys.Add(skillKey);

                result.Add(new UpgradeChoice
                {
                    tag = UpgradeTag.Skills,
                    skillUpgrade = skill
                });
            }
        }

        return result;
    }

    private string GetSkillUpgradeKey(SkillUpgradeRuntime skill)
    {
        if (skill.isNewSkill)
            return $"{skill.skillData.skillName}_NEW";

        if (skill.upgradeType == SkillUpgradeType.LevelUp)
            return $"{skill.skillData.skillName}_LEVEL";

        return $"{skill.skillData.skillName}_STAT_{skill.projectileStat}";
    }

}

[System.Serializable]
public class UpgradeChoice
{
    public UpgradeTag tag;

    public StatsUpgrade statUpgrade;
    public SkillUpgradeRuntime skillUpgrade;
}

