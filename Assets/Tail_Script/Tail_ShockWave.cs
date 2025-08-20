using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_ShockWave : MonoBehaviour
{
    public float waveDamage;
    float currentTime;
    //GameObject Boom;
    //Transform startPos;
    //Vector3[] pos = new Vector3[8];
    private void Awake()
    {
        //Boom = Resources.Load<GameObject>("Tail_Prefab/Boom");

    }

    void Start()
    {
        currentTime=0;
        //startPos = this.transform;
        StartCoroutine(WaveDamageDown());
        Invoke("DestroyBullet", 1.2f);
        //pos[0] = new Vector3(0,  10);
        //pos[1] = new Vector3(7.2f,  + 7.2f);
        //pos[2] = new Vector3(10, 0);
        //pos[3] = new Vector3(7.2f,  - 7.2f);
        //pos[4] = new Vector3(0, - 10);
        //pos[5] = new Vector3(- 7.2f,  - 7.2f);
        //pos[6] = new Vector3(- 10, 0);
        //pos[7] = new Vector3(- 7.2f,  + 7.2f);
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
        yield return new WaitForSeconds(0.2f);
        waveDamage = waveDamage / 1.2f;
        yield return new WaitForSeconds(0.2f);
        waveDamage = waveDamage / 1.2f;
        yield return new WaitForSeconds(0.2f);
        waveDamage = waveDamage / 1.2f;
        yield return new WaitForSeconds(0.1f);
        //for (int i = 0; i < 8; i++)
        //{
        //    GameObject boom = Instantiate(Boom, startPos.position + pos[i], transform.rotation);
        //    boom.GetComponent<Tail_Boom>().waveDamage = waveDamage;
        //}
        yield return new WaitForSeconds(0.1f);
        waveDamage = waveDamage / 1.2f;
        yield break;
    }
    void DestroyBullet()
    {
        Destroy(gameObject);
    }
}

