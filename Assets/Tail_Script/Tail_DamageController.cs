using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_DamageController : MonoBehaviour
{
    protected float hp;
    protected float downGauge;
    [HideInInspector] public float EnemyAtkDmg;
    [HideInInspector] public int criticalText_var;
    public virtual void EnemyOnDamage(float damage)
    {
        hp -= damage;
        downGauge -= damage;
        if (hp <= 0)
        {
            //Death()
        }

    }
    public virtual void EnemyOnDamageWithTail(float damage)
    {
        hp -= damage;
        downGauge -= 2 * damage;
        criticalText_var = 1;
        if (hp <= 0)
        {
            //Death()
        }

    }
    public virtual void PlayerOnDamage(float damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            //Death()
        }

    }
}
