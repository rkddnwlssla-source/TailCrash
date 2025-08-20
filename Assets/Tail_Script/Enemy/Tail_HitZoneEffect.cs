using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_HitZoneEffect : MonoBehaviour
{
    public float AOEDamage;
    float currentTime;
    bool isDamaged_Player;
    public float hitTime;

    private void Awake()
    {
        currentTime = 0;
        isDamaged_Player = false;
    }

    void Start()
    {
        currentTime = 0;
    }
    private void Update()
    {
        if (!gameObject.activeSelf)
        {
            currentTime = 0;
        }
        else
        {
            currentTime += Time.deltaTime;
        }
        
        if(currentTime > hitTime+0.05f)
        {
            currentTime = 0;
            isDamaged_Player = false;
            gameObject.SetActive(false);
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && currentTime > hitTime && isDamaged_Player == false)
        {
            collision.gameObject.GetComponent<Tail_DamageController>()?.PlayerOnDamage(AOEDamage);
            isDamaged_Player = true;
        }

    }



}
