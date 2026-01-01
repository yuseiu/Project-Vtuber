using UnityEngine;

public class FireballBehavior : SkillBehavior
{
    public SkillProjectileStats skillProjectileStats;

    protected override void Cast()
    {
        skillProjectileStats.projectileCount = runtime.runtimProjectileStats.projectileCount;
        skillProjectileStats.spreadAngle = runtime.runtimProjectileStats.spreadAngle;
        skillProjectileStats.shootCircle = runtime.runtimProjectileStats.shootCircle;

        if (runtime.baseData.projectilePrefab == null)
        {
            Debug.LogError("Missing projectile prefab!");
            gameObject.SetActive(false);
            return;
        }

        if (skillProjectileStats.shootCircle)
            SpawnCircle();
        else
            SpawnCone();

        gameObject.SetActive(false);
    }

    private void SpawnCone()
    {
        float count = Mathf.Max(1, skillProjectileStats.projectileCount);
        float baseAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;

        if (count == 1)
        {
            SpawnProjectile(baseAngle);
            return;
        }

        float half = skillProjectileStats.spreadAngle / 2f;
        float step = skillProjectileStats.spreadAngle / (count - 1);

        for (int i = 0; i < count; i++)
        {
            float angle = baseAngle - half + step * i;
            SpawnProjectile(angle);
        }
    }

    private void SpawnCircle()
    {
        float count = Mathf.Max(1, skillProjectileStats.projectileCount);
        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            SpawnProjectile(step * i);
        }
    }

    private void SpawnProjectile(float angle)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;

        GameObject proj = SkillPool.Instance.GetProjectile(runtime.baseData.skillName, runtime.baseData.projectilePrefab);

        proj.transform.position = caster.transform.position + (Vector3)(dir * runtime.baseData.spawnOffset);
        proj.transform.rotation = Quaternion.Euler(0, 0, angle);

        proj.SetActive(true);
        proj.GetComponent<BaseProjectile>().Init(runtime, caster, dir);
    }
}
