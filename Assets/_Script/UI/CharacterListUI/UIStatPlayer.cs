using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIStatPlayer : MonoBehaviour
{
    public static UIStatPlayer Instance { get; private set; }

    [Header("Root Panel")]
    public GameObject panelRoot;

    [Header("Avatar")]
    public Image avatarImage;
    [Header("VtuberName")]
    public TMP_Text VtuberName;
    [Header("MaxHP UI")]
    public TMP_Text StatMaxHP;
    public TMP_Text MaxHPBaseValue;
    public TMP_Text MaxHPBonusValue;
    public TMP_Text MaxHPTotalValue;

    [Header("Damage UI")]
    public TMP_Text StatDamage;
    public TMP_Text DamageBaseValue;
    public TMP_Text DamageBonusValue;
    public TMP_Text DamageTotalValue;

    [Header("Speed UI")]
    public TMP_Text StatSpeed;
    public TMP_Text SpeedBaseValue;
    public TMP_Text SpeedBonusValue;
    public TMP_Text SpeedTotalValue;

    [Header("Luck UI")]
    public TMP_Text StatLuck;
    public TMP_Text LuckBaseValue;
    public TMP_Text LuckBonusValue;
    public TMP_Text LuckTotalValue;

    [Header("Reference")]
    public PlayerStat playerStat;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (playerStat == null)
            playerStat = PlayerStat.Instance;

        if (panelRoot.activeSelf)
            panelRoot.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleUI();
        }
    }

    public void ToggleUI()
    {
        bool willShow = !panelRoot.activeSelf;
        panelRoot.SetActive(willShow);

        if (willShow)
            UpdateUI();
    }

    public void UpdateUI()
    {
        if (playerStat == null) return;

        CharacterStat baseStat = playerStat.PlayerStats;
        CharacterStat bonus = playerStat.BonusStats;
        CharacterStat total = playerStat.TotalStats;

        string green = "#32CD32";

        // Avatar
        if (avatarImage != null && playerStat.characterInformation != null)
            avatarImage.sprite = playerStat.characterInformation.Avatar;
        // VtuberName
        if (VtuberName != null && playerStat.characterInformation != null)
            VtuberName.text = playerStat.characterInformation.Name;
        // ===== Max HP =====
        StatMaxHP.text = "Max HP:";
        MaxHPBaseValue.text = baseStat.MaxHP.ToString();
        MaxHPBonusValue.text = $"<color={green}>+ {bonus.MaxHP}</color>";
        MaxHPTotalValue.text = $"= {total.MaxHP}";

        // ===== Damage =====
        StatDamage.text = "Damage:";
        DamageBaseValue.text = baseStat.Damage.ToString();
        DamageBonusValue.text = $"<color={green}>+ {bonus.Damage}</color>";
        DamageTotalValue.text = $"= {total.Damage}";

        // ===== Speed =====
        StatSpeed.text = "Speed:";
        SpeedBaseValue.text = baseStat.Speed.ToString();
        SpeedBonusValue.text = $"<color={green}>+ {bonus.Speed}</color>";
        SpeedTotalValue.text = $"= {total.Speed}";

        // ===== Luck =====
        StatLuck.text = "Luck:";
        LuckBaseValue.text = baseStat.Luck.ToString();
        LuckBonusValue.text = $"<color={green}>+ {bonus.Luck}</color>";
        LuckTotalValue.text = $"= {total.Luck}";
    }
}
