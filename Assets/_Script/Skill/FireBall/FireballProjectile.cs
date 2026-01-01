using System.Threading;
using UnityEngine;

public class FireballProjectile : BaseProjectile
{
    public Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth hp = other.GetComponent<EnemyHealth>();
            EnemyMovement em = other.GetComponent<EnemyMovement>();
            if(em != null)
            {
                if (!em.isPushed)
                {
                    if (stats.push)
                    {
                        em.isPushed = true;
                    }
                }
            }
            if (hp != null)
            {
                hp.TakeDamage(stats.damage);
            }
        }
    }
   
}

