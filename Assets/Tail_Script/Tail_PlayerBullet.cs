using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_PlayerBullet : Tail_DamageController
{
    Animator animator;
    Rigidbody2D rigidBody;
    public float bulletSpeed;
    public float bulletDamage;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rigidBody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Invoke("OffBullet", 5);
    }


    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "EnemyBoss")
        {
            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamage(bulletDamage);
            Tail_Player.GetInstance_Player().combo += 1;
            if (Tail_GameManager.isStackAttackUnlock)
            {
                collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack++;
                collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().isStack = true;
            }
            OffBullet();
        }
        if  (collision.gameObject.tag == "HitBox")
        {
            collision.gameObject.transform.parent.GetComponent<Tail_DamageController>()?.EnemyOnDamage(bulletDamage);
            Tail_Player.GetInstance_Player().combo += 1;
            if (Tail_GameManager.isStackAttackUnlock)
            {
                collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack++;
                collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().isStack = true;
            }
            OffBullet();
        }
    }
    void OffBullet()
    {

        animator.SetBool("isBreak", true);
        this.rigidBody.velocity = new Vector2(0,0);
        Invoke("Destroy", 0.4f);

    }

    void Destroy()
    {
        gameObject.SetActive(false);
    }

}
