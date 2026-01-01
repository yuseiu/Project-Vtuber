using UnityEngine;

public abstract class BaseProjectile : MonoBehaviour
{
    public SkillBaseStats stats;
    protected Vector2 direction;
    protected GameObject caster;
    protected bool enableKnockback = false;
    private PlayerHealth playerHealth;

    public virtual void Init(SkillRuntimeData runtime, GameObject caster, Vector2 dir)
    {
        this.caster = caster;
        this.direction = dir.normalized;

        playerHealth = caster.GetComponent<PlayerHealth>();

        // copy stat runtime
        stats.damage = runtime.runtimeStats.damage + caster.GetComponent<PlayerStat>().TotalStats.Damage;
        stats.speed = runtime.runtimeStats.speed;
        stats.duration = runtime.runtimeStats.duration;
        stats.size = runtime.runtimeStats.size;
        stats.push = runtime.runtimeStats.push;
        // NEW: lấy knockback
        RotateTowardsDirection(direction);
        SizeModify(stats.size);
    }

    protected virtual void Update()
    {
        if (playerHealth != null && playerHealth.IsDeath)
        {
            TurnOffSkills();
            return;
        }

        stats.duration -= Time.deltaTime;
        if (stats.duration <= 0f)
        {
            TurnOffSkills();
            return;
        }

        Move();
    }

    protected virtual void Move()
    {
        transform.position += (Vector3)(direction * stats.speed * Time.deltaTime);
    }

    protected virtual void RotateTowardsDirection(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    protected virtual void TurnOffSkills()
    {
        gameObject.SetActive(false);
    }

    protected void SizeModify(float size)
    {
        transform.localScale = Vector3.one * size;
    }
}
