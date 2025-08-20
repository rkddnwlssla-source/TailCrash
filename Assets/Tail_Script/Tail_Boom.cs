using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_Boom : MonoBehaviour
{
    public float waveDamage;
  
    void Start()
    {

        Invoke("DestroyBullet", 0.3f);
    }


    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "EnemyBoss")
        {
            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamage(waveDamage);
        }
    }
    IEnumerator WaveDamageDown()
    {
        yield return new WaitForSeconds(0.2f);
        waveDamage = waveDamage / 1.2f;
        yield break;
    }
    void DestroyBullet()
    {
        Destroy(gameObject);
    }
}

