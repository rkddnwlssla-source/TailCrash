using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_EnemyBossShockWave : MonoBehaviour
{
    public float waveDamage;
    float currentTime;
    Animator animator;
    bool isDamaged_Player;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        isDamaged_Player = false;
        StartCoroutine(WaveDamageDown());
        currentTime = 0;
    }


    void Update()
    {
        if (!gameObject.activeSelf)
        {
            currentTime = 0;
        }
        else
        {
            currentTime += Time.deltaTime;
        }

        if (currentTime > 1.2f)
        {
            animator.Rebind();
            currentTime = 0;
            isDamaged_Player = false;
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && isDamaged_Player == false)
        {
            collision.gameObject.GetComponent<Tail_DamageController>()?.PlayerOnDamage(waveDamage);
            isDamaged_Player = true;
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
        waveDamage = waveDamage / 1.2f;
        yield break;
    }

}
