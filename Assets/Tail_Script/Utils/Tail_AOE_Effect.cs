using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tail_AOE_Effect : MonoBehaviour
{
    public float AOEDamage;
    float currentTime;
    bool isDamaged_Player;
    bool isDamaged_Tail;
    Tail_Player player;

    private void Awake()
    {
        player = Tail_Player.GetInstance_Player();
        currentTime = 0;
        isDamaged_Player = false;
        isDamaged_Tail = false;
    }

    void Start()
    {
        Invoke("DestroyBullet", 2.6f);
    }
    private void Update()
    {
        currentTime += Time.deltaTime;
    }
   

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && currentTime > 2.5f && isDamaged_Player == false)
        {
            collision.gameObject.GetComponent<Tail_DamageController>()?.PlayerOnDamage(AOEDamage);
            isDamaged_Player = true;
        }
        if (collision.gameObject.CompareTag("Tail") && currentTime > 2.5f && isDamaged_Tail == false)
        {
            player.isTailAOEHit= true; 
            collision.gameObject.GetComponent<Tail_Tail>().isAOEHit = true;
            isDamaged_Tail = true;
        }
    }
   
    void DestroyBullet()
    {
        Destroy(gameObject);
    }

}
