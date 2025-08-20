using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class Tail_EnemyAOE : Tail_EnemyController
{
    // 광역 공격 몹
    int dir_x, dir_y;
    float speed_x, speed_y;
    float time;
    public float traceRange;  // 추적범위 (원반지름)
    public float AOEStartRange;  // 범위공격 사용시작거리 (원반지름 3~5f)
    public float AOERange;  // 범위공격 크기

    bool isTrace;
    float var;
    float coolTime;
    float currentTime;
    bool isFreeze;  // 움직임 멈추는지

    GameObject AOE_Effect;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        collider = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        EnemyCurrentHp = EnemyHP;
        hp = EnemyCurrentHp;
        enemyHpSlider.gameObject.SetActive(false);
        EnemyAtkDmg = EnemyAtk;
        var = 0;
        currentTime = 0;
        coolTime = 3;
        AOE_Effect = Resources.Load<GameObject>("Tail_Prefab/AOE_Effect");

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
        Collider2D[] collider2D1 = Physics2D.OverlapCircleAll(gameObject.transform.position, traceRange);
        foreach (Collider2D collider in collider2D1)
        {
            if (collider.CompareTag("Player") && var == 0 && isFreeze == false &&!isKnockBack)
            {
                if(collider.transform.position.x - transform.position.x < 0)
                {
                    sprite.flipX = true;
                }
                else
                {
                    sprite.flipX = false;
                }
                speed_x = 0;
                speed_y = 0;
                transform.position = Vector3.MoveTowards(transform.position, collider.transform.position, Time.deltaTime * speed);
                isTrace = true;

                Collider2D[] collider2D2 = Physics2D.OverlapCircleAll(gameObject.transform.position, AOEStartRange);
                foreach (Collider2D collider2 in collider2D2)
                {
                    if (collider2.CompareTag("Player") && var == 0)
                    {
                        if (currentTime < 0)
                        {
                            isFreeze = true;
                            GameObject AOE_EffectCopy = Instantiate(AOE_Effect, gameObject.transform.position, transform.rotation);
                            AOE_EffectCopy.transform.localScale += new Vector3(AOERange, AOERange, AOERange);
                            AOE_EffectCopy.GetComponent<Tail_AOE_Effect>().AOEDamage = EnemyAtk * 1.5f;
                            currentTime = coolTime;
                            Invoke("FreezeOff", 2.5f);
                        }
                    }
                }

            }
            else
            {
                isTrace = false;
            }
        }
        if (currentTime >= 0)
        {
            currentTime -= Time.deltaTime;
        }

        if (EnemyCurrentHp != hp && EnemyCurrentHp > 0)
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

            if (EnemyCurrentHp <= 0 && isDead == false)   // 몹 죽었을때
            {
                isDead = true;
                Tail_GameManager.MonsterDeadCNT++;
                Tail_GameManager.monsterFieldCount--;
                if (this.GetComponent<Tail_EnemyData>().EnemyCost ==3)
                {
                    Tail_GameManager.EliteMonsterDeadCNT++;
                }
                if (this.GetComponent<Tail_EnemyData>().isBoss == true)
                {
                    Tail_GameManager.isBossDead = true;
                    Tail_GameManager.monsterFieldCount -= 10;
                }
                var = 1;
                sprite.color = new Color(1, 0, 0.5f, 0.5f);
                sprite.flipY = true;
                collider.enabled = false;
                StartCoroutine(TailDropEnemy(100, "enemyEliteTail", gameObject.transform.position));
                StartCoroutine(TailDrop(0));  //30퍼센트확률로 꼬리드롭 0~100 변경가능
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
    public void FixedUpdate()
    {
        if (!isKnockBack)
        {
            if (isFreeze == false)
            {
                rigid.velocity = new Vector2(speed_x, speed_y);
            }
            else
            {
                rigid.velocity = new Vector2(0, 0);
            }
            if (time > 2 && isTrace == false)
            {
                RandomVelocity();

                time = 0;
            }
            else if (time <= 2)
            {
                time += Time.deltaTime;
            }
        }
    }

    void RandomVelocity()
    {
        dir_x = Random.Range(-1, 2);
        dir_y = Random.Range(-1, 2);
        speed_x = dir_x * speed;
        speed_y = dir_y * speed;
    }
    IEnumerator Trace()  // error떠서 코루틴사용안하고 update로 그냥 옮김
    {
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, traceRange);
        foreach (Collider2D collider in collider2D)
        {
            if (collider.CompareTag("Player"))
            {

                speed_x = 0;
                speed_y = 0;
                transform.position = Vector3.MoveTowards(transform.position, collider.transform.position, Time.deltaTime * speed);
                isTrace = true;
            }
            else
            {
                isTrace = false;
            }
            yield return new WaitForSeconds(0);
        }
    }
    void FreezeOff()
    {
        isFreeze = false;
    }
}

