using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_PlayerBullet2 : Tail_DamageController
{
    public float bulletSpeed;
    public float bulletDamage;


    private void Awake()
    {

    }

    void Start()
    {
        Invoke("DestroyBullet2", 0.3f);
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
            StartCoroutine(DestroyBullet());
        }
    }
    IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
        yield break;
    }
    void DestroyBullet2()
    {

        Destroy(gameObject);     
    }

}
