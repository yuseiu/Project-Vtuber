using UnityEngine;
using System.Collections.Generic;

public class SkillPool : MonoBehaviour
{
    public static SkillPool Instance { get; private set; }

    private Transform root; // SkillPoolManager gốc
    private Transform behaviorRoot;
    private Dictionary<string, List<GameObject>> pools = new Dictionary<string, List<GameObject>>();
    private Dictionary<string, Transform> skillContainers = new Dictionary<string, Transform>();
    private Dictionary<string, GameObject> behaviorPool = new Dictionary<string, GameObject>();


    void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // root pool của projectile
        GameObject exist = GameObject.Find("SkillPoolManager");
        if (exist == null)
            exist = new GameObject("SkillPoolManager");

        root = exist.transform;

        // root pool cho behavior
        GameObject bRoot = GameObject.Find("SkillBehaviorRoot");
        if (bRoot == null)
            bRoot = new GameObject("SkillBehaviorRoot");

        behaviorRoot = bRoot.transform;
    }
    public GameObject GetBehavior(SkillData data)
    {
        string key = data.skillName;

        // Nếu behavior đã tồn tại → dùng lại
        if (behaviorPool.ContainsKey(key))
            return behaviorPool[key];

        // Chưa có → tạo mới và lưu
        GameObject obj = Instantiate(data.behaviorPrefab, behaviorRoot);
        obj.name = key + "_Behavior";
        obj.SetActive(false);

        behaviorPool[key] = obj;

        return obj;
    }

    /// <summary>
    /// Lấy projectile theo skill, tự tạo container riêng cho từng skill
    /// </summary>
    public GameObject GetProjectile(string skillName, GameObject prefab)
    {
        // ============================
        // 1. Tạo container riêng cho skill
        // ============================
        if (!skillContainers.ContainsKey(skillName))
        {
            GameObject container = new GameObject(skillName);
            container.transform.SetParent(root);
            skillContainers[skillName] = container.transform;
        }

        Transform skillParent = skillContainers[skillName];

        // ============================
        // 2. Tạo pool list cho skill
        // ============================
        if (!pools.ContainsKey(skillName))
        {
            pools[skillName] = new List<GameObject>();
        }

        List<GameObject> poolList = pools[skillName];

        // ============================
        // 3. Tìm object chưa active
        // ============================
        foreach (var obj in poolList)
        {
            if (!obj.activeSelf)
                return obj;
        }

        // ============================
        // 4. Không có → tạo mới vào đúng container
        // ============================
        GameObject newObj = Object.Instantiate(prefab, skillParent);
        newObj.SetActive(false);
        poolList.Add(newObj);

        return newObj;
    }
}
