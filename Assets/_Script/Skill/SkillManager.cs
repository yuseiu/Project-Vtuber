using UnityEngine;
using System.Collections.Generic;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance { get; private set; }
    [Header("Skills")]
    public List<SkillSlot> skillSlots = new List<SkillSlot>();
    public int slotCount = 2;   // Số lượng slot muốn có

    [Header("References")]
    public Transform arrowAimDirection; // hướng cast, thường là arrow xoay quanh player

    [Header("Auto Attack Settings")]
    public float rangeAttack = 5f;
    public LayerMask enemyLayer;

    public GameObject Caster => this.gameObject;

    void Awake()
    {
        //if (Instance != null && Instance != this)
        //{
        //    Destroy(gameObject);
        //    return;
        //}

        Instance = this;
        SyncSlots();
        InitializePresetSkills();   
    }

    void Update()
    {
        Vector2 aimDirection = (arrowAimDirection != null)
            ? (arrowAimDirection.position - Caster.transform.position).normalized
            : Vector2.right;

        foreach (var slot in skillSlots)
        {
            slot.TickCooldown(Time.deltaTime);
        }

        // Auto attack nếu có enemy trong range => nhưng vẫn dùng arrowAimDirection
        if (EnemyInRange())
        {
            foreach (var slot in skillSlots)
            {
                if (slot.HasSkill && slot.IsReady)
                {
                    slot.Activate(Caster, aimDirection);
                }
            }
        }


        // TEST bằng phím nếu muốn
        if (Input.GetKeyDown(KeyCode.Alpha1) && skillSlots.Count > 0)
        {
            skillSlots[0].Activate(Caster, aimDirection);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && skillSlots.Count > 0)
        {
            skillSlots[0].LevelUp();
        }
    }
    public void SyncSlots()
    {
        int target = skillSlots.Count + slotCount;

        while (skillSlots.Count < target)
        {
            skillSlots.Add(new SkillSlot());
        }
    }

    private bool EnemyInRange()
    {
        Vector2 center = Caster.transform.position;
        Vector2 boxSize = new Vector2(rangeAttack * 2f, rangeAttack * 1.1f);
        Collider2D col = Physics2D.OverlapBox(center, boxSize, 0f, enemyLayer);
        return col != null;
    }
    private void OnDrawGizmosSelected()
    {
        Vector2 boxSize = new Vector2(rangeAttack * 2f, rangeAttack * 1.1f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, boxSize);
    }
    private void InitializePresetSkills()
    {
        foreach (var slot in skillSlots)
        {
            if (slot.presetSkill != null)
            {
                slot.SetSkill(slot.presetSkill);
                Debug.Log($"[SkillManager] Load preset skill: {slot.presetSkill.skillName}");
            }
        }
    }

    // Gán kỹ năng vào slot
    public void EquipSkill(SkillData newSkill)
    {
        if (newSkill == null)
        {
            Debug.LogWarning("[SkillManager] Skill null, không thể equip!");
            return;
        }

        for (int i = 0; i < skillSlots.Count; i++)
        {
            if (skillSlots[i].runtime.baseData == null)
            {
                skillSlots[i].SetSkill(newSkill);
                Debug.Log($"[SkillManager] Trang bị {newSkill.skillName} vào slot {i}");
                return;
            }
        }

        Debug.LogWarning("[SkillManager] Không còn slot trống!");
    }

}
