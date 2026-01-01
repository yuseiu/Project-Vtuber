using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillBoxUI : MonoBehaviour
{
    public Image icon;
    public Image backgroundCooldown;
    public TextMeshProUGUI cooldownText;
    public TextMeshProUGUI LvText;

    private SkillSlot slot;

    public void SetSlot(SkillSlot skillSlot)
    {
        slot = skillSlot;
        slot.OnSkillChanged += RefreshUI;
        RefreshUI(slot);
    }

    private void OnDestroy()
    {
        if (slot != null)
            slot.OnSkillChanged -= RefreshUI;
    }
    private void RefreshUI(SkillSlot s)
    {
        if (icon == null) return;

        if (s.runtime != null && s.runtime.baseData != null)
        {
            icon.sprite = s.runtime.baseData.icon;
            icon.enabled = true;
            LvText.gameObject.SetActive(true);
            LvText.text = $"Lv {s.runtime.level}";
        }
        else
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }
    void Update()
    {
        if (slot == null || slot.runtime == null) return;

        float percent = slot.RemainingCooldownPercent;

        // Fill cooldown background
        if (backgroundCooldown != null)
        {
            backgroundCooldown.fillAmount = percent;
            backgroundCooldown.gameObject.SetActive(!slot.IsReady);
        }

        // Show cooldown text
        if (cooldownText != null)
        {
            if (slot.IsReady)
            {
                cooldownText.gameObject.SetActive(false);
            }
            else
            {
                cooldownText.text = $"{slot.RemainingCooldown:F1}s";
                cooldownText.gameObject.SetActive(true);
            }
        }
    }
}
