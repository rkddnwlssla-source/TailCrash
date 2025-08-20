using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;
using TMPro;
using System;

public class Tail_EnemySmall : Tail_EnemyController
{
    int dir_x, dir_y;
    float speed_x, speed_y;
    float time;
    
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        collider = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        EnemyCurrentHp = EnemyHP;
        hp = EnemyCurrentHp;
        enemyHpSlider.gameObject.SetActive(false);
        EnemyAtkDmg = EnemyAtk;
    }
    private void Start()
    {
        ObjectManager = Tail_ObjectManager.GetInstance_ObjectManager();
    }
    // Update is called once per frame
    void Update()
    {
        if (isRevie)
        {
            Revive();
            isRevie = false;
            EnemyCurrentHp = EnemyHP;
            isDead = false;
        }
        if (EnemyCurrentHp != hp && EnemyCurrentHp > 0)     //Hp 감소시
        {
            float dmg = EnemyCurrentHp - hp;
            if (criticalText_var == 1)
            {
                GameObject hudText2 = ObjectManager.MakeObject("C_DMGText");
                //GameObject hudText2 = Instantiate(hudDamageText2);
                hudText2.transform.position = hudPos.position;
                hudText2.GetComponent<DamageText>().damage = (int)dmg;
                if (dmg >= (int)CDamageColor.CDamage1 && dmg <= (int)CDamageColor.CDamage2)
                {
                    hudText2.GetComponent<TextMeshPro>().color = C_Color1;
                    hudText2.GetComponent<TextMeshPro>().fontSize = CFontSize1;
                }
                else if (dmg >= (int)CDamageColor.CDamage2 && dmg <= (int)CDamageColor.CDamage3)
                {
                    hudText2.GetComponent<TextMeshPro>().color = C_Color2;
                    hudText2.GetComponent<TextMeshPro>().fontSize = CFontSize2;
                }
                else if (dmg >= (int)CDamageColor.CDamage3)
                {
                    hudText2.GetComponent<TextMeshPro>().color = C_Color3;
                    hudText2.GetComponent<TextMeshPro>().fontSize = CFontSize3;
                }
                else
                {
                    hudText2.GetComponent<TextMeshPro>().color = C_Color1;
                    hudText2.GetComponent<TextMeshPro>().fontSize = CFontSize1;
                }
                criticalText_var = 0;
            }
            else
            {
                GameObject hudText = ObjectManager.MakeObject("N_DMGText");
                hudText.transform.position = hudPos.position;
                hudText.GetComponent<DamageText>().damage = (int)dmg;
                if (dmg >= (int)NDamageColor.NDamage1 && dmg <= (int)NDamageColor.NDamage2)
                {
                    hudText.GetComponent<TextMeshPro>().color = N_Color1;
                    hudText.GetComponent<TextMeshPro>().fontSize = NFontSize1;
                }
                else if (dmg >= (int)NDamageColor.NDamage2)
                {
                    hudText.GetComponent<TextMeshPro>().color = N_Color2;
                    hudText.GetComponent<TextMeshPro>().fontSize = NFontSize2;
                }
                else
                {
                    hudText.GetComponent<TextMeshPro>().color = N_Color1;
                    hudText.GetComponent<TextMeshPro>().fontSize = NFontSize1;
                }
            }
            EnemyCurrentHp = hp;

            ActiveHpSlider();

            if (EnemyCurrentHp <= 0 && isDead == false)     // 죽을시
            {
                isDead = true;
                Tail_GameManager.MonsterDeadCNT++;
                Tail_GameManager.monsterFieldCount--;
                if (this.GetComponent<Tail_EnemyData>().EnemyCost == 3)
                {
                    Tail_GameManager.EliteMonsterDeadCNT++;
                }
                if (this.GetComponent<Tail_EnemyData>().isBoss == true)
                {
                    Tail_GameManager.isBossDead = true;
                    Tail_GameManager.monsterFieldCount -= 10;
                }
                sprite.color = new Color(1, 0, 0.5f, 0.5f);
                sprite.flipY = true;
                collider.enabled = false;
                StartCoroutine(TailDropEnemy(100, "enemySmallTail", gameObject.transform.position));
                StartCoroutine(TailDrop(0));  //35퍼센트확률로 꼬리드롭 0~100 변경가능
                Invoke("DeActive", 1);
                Invoke("UnActiveHpSlider", 1);
                StopMove();

            }
            else
            {
                if (!isKnockBack)
                {
                    StartCoroutine(KnockBack(posX, posY));  // 넉백
                }

                Invoke("UnActiveHpSlider", 5);
                sprite.color = new Color(1, 0.9f, 0.02f, 0.5f);
                Invoke("ReturnEnemyColor", 1);
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            posX = this.transform.position.x - collision.transform.position.x;
            posY = this.transform.position.y - collision.transform.position.y;
            PlayerHit = true;
            if (!isKnockBack)
            {
                StartCoroutine(KnockBack(posX, posY));  // 넉백
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)     //꼬리 충돌시 포지션 계산용
    {
        if (collision.gameObject.CompareTag("Tail"))
        {
            posX = this.transform.position.x - collision.transform.position.x;
            posY = this.transform.position.y - collision.transform.position.y;
            TailHit = true;
        }
        if (collision.gameObject.CompareTag("Bullet"))
        {
            posX = this.transform.position.x - collision.transform.position.x;
            posY = this.transform.position.y - collision.transform.position.y;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)      //꼬리 충돌시 포지션 계산용
    {

    }

    public void FixedUpdate()
    {
        if (!isKnockBack)
        {
            rigid.velocity = new Vector2(speed_x, speed_y);
            if (time > 2)
            {
                RandomVelocity();
                time = 0;
            }
            else
            {
                time += Time.deltaTime;
            }
        }
    }

    void RandomVelocity()
    {
        dir_x = UnityEngine.Random.Range(-1, 2);
        dir_y = UnityEngine.Random.Range(-1, 2);
        speed_x = dir_x * speed;
        speed_y = dir_y * speed;
    }
}
