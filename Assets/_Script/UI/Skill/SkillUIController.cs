using UnityEngine;

public class SkillUIController : MonoBehaviour
{
    //public SkillBoxUI[] skillBoxes; // size = 7
    public GameObject skillBoxUIPrefab;     // prefab SkillBoxUI
    public Transform skillBoxContainer;     // parent chứa UI

    void Start()
    {
        if (SkillManager.Instance == null)
        {
            Debug.LogWarning("SkillManager.Instance is null. UI won't be initialized.");
            return;
        }

        // clear UI
        foreach (Transform child in skillBoxContainer)
            Destroy(child.gameObject);

        var slots = SkillManager.Instance.skillSlots;

        // Tạo UI dựa vào số lượng skillSlots
        for (int i = 0; i < slots.Count; i++)
        {
            GameObject uiGO = Instantiate(skillBoxUIPrefab, skillBoxContainer);
            SkillBoxUI box = uiGO.GetComponent<SkillBoxUI>();
            box.SetSlot(slots[i]);
        }
    }
}
