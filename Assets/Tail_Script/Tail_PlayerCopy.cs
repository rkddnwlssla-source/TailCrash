using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;
using Random = UnityEngine.Random;

public class Tail_PlayerCopy : Tail_DamageController
{
    Tail_Player player;
    Rigidbody2D rigid;
    [HideInInspector] SpriteRenderer sprite;
    [HideInInspector] BoxCollider2D collider;

    //Attack
    public float attackRange;   // 공격사정거리
    float attackRange_var;   // 공격사정거리 저장용
    GameObject bullet1;
    GameObject bullet2;
    public float coolTime;   // 공격 쿨타임
    private float currentTime;
    public float attackDamage;
    [HideInInspector] public int combo; // 공격 콤보

    [HideInInspector] public int tailCount; // 현재 붙어있는 tail 수
    [HideInInspector] private int tailCount_var; // 현재 붙어있는 tail 수 저장용
    [HideInInspector] private int tailCount_var2; // 현재 붙어있는 tail 수 저장용2
    public GameObject[] tail;
    [HideInInspector] public int num_var;  // 꼬리 번호 계산용저장값


    //buff
    [HideInInspector] public int headEnhance_point;  // 꼬리 획득시 머리 강화 스택

    float angle;
    float x, y;


    [HideInInspector] public float headDamage_Accumulated; // 머리로 입힌 누적데미지
    [HideInInspector] public float headDamage_Maximum; // 머리로 입힌 최대데미지


    [HideInInspector] public float tailCost;  // 현재 tailCost 합계
    float tailCost_var;  // 계산 저장용값
    [HideInInspector] public float tailCostDamage;  // cost 이용한 데미지 계산값 
    float tailCostDamage_var;  // 계산 저장용값
    public int tailCostNum;  // 5단위로 테일 코스트 구분
    public float tailGauge;


    int k;

    private void Awake()
    {


        rigid = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        collider = GetComponent<BoxCollider2D>();


        tailCount = 0;
        tailCount_var = 0;
        tailCount_var2 = 0;
        num_var = 500;   // 임의의 수 숫자 의미는 없음 (0~20 금지)

        currentTime = 0;

        tailCost = 0;
        tailCost_var = 0;
        tailCostDamage = 0;
        k = 1;
        attackRange_var = attackRange;
        bullet1 = Resources.Load<GameObject>("Tail_Prefab/PlayerBullet1");
        bullet2 = Resources.Load<GameObject>("Tail_Prefab/PlayerBullet2");
    }

    private void Start()
    {
        player = Tail_Player.GetInstance_Player();
    }
    private void Update()
    {
        attackDamage = player.attackDamage;


        BulletAttack();
        currentTime -= Time.deltaTime;





        if (tailCost != tailCost_var)  // 코스트 관련 데미지 계산
        {
            tailCost_var = tailCost;

            if (tailCost < 5)
            {
                attackRange = attackRange_var;
            }
            else
            {
                attackRange = attackRange_var + 0.15f * (tailCost - 5);
            }
            while ((tailCost / 5 - k) >= 0)
            {
                k++;
                tailCostDamage_var++;
            }

            tailCostDamage = Mathf.Log(tailCost + 2, 5 * (tailCost / 5 + 1)) + tailCostDamage_var;

            k = 1;
            tailCostDamage_var = 0;
        }

    }

    void BulletAttack()
    {
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, attackRange);
        foreach (Collider2D collider in collider2D)
        {
            if (collider.tag == "Enemy" || collider.tag == "EnemyBoss")
            {
                if (headEnhance_point < 3)
                {
                    if (currentTime <= 0)
                    {
                        GameObject bulletcopy = Instantiate(bullet1, gameObject.transform.position, transform.rotation);
                        float bulletSpeed = bulletcopy.GetComponent<Tail_PlayerBullet>().bulletSpeed;
                        bulletcopy.GetComponent<Tail_PlayerBullet>().bulletDamage = 0.5f * attackDamage * (1 + 0.05f * combo)  //머리공격 데미지계산식
                            * (1 + 0.3f * (tailCostDamage));
                        Vector3 bulletVec = collider.transform.position - gameObject.transform.position;
                        Rigidbody2D bulletRigid = bulletcopy.GetComponent<Rigidbody2D>();
                        bulletRigid.velocity = Mathf.Abs(bulletSpeed) * bulletVec * 1f;
                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임
                        headDamage_Accumulated += 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * (tailCostDamage));
                        if (headDamage_Maximum < 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * (tailCostDamage)))
                        {
                            headDamage_Maximum = 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * (tailCostDamage));
                        }
                        Tail_Player.GetInstance_Player().tailGaugeCnt++;
                    }
                }
                else
                {
                    if (currentTime <= 0)
                    {
                        x = gameObject.transform.position.x - collider.transform.position.x;
                        y = gameObject.transform.position.y - collider.transform.position.y;
                        if (x < 0 && y < 0)
                        {
                            angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                        }
                        else if (x < 0 && y > 0)
                        {
                            angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                        }
                        else if (x > 0 && y < 0)
                        {
                            angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                        }
                        else if (x > 0 && y > 0)
                        {
                            angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                        }


                        Vector3 Pos = (gameObject.transform.position + collider.transform.position) / 2
                            + 0.3f * (collider.transform.position - gameObject.transform.position);
                        GameObject bulletcopy2 = Instantiate(bullet2, Pos, transform.rotation);
                        float bulletSpeed2 = bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletSpeed;
                        bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 0.5f * attackDamage * (1 + 0.05f * combo)
                            * (1 + 0.3f * tailCostDamage);


                        //Vector3 enemyDirection = (collider.transform.position - gameObject.transform.position).normalized;
                        //Vector3 perpendicularVector = Vector3.Cross(enemyDirection, Vector3.forward);
                        //Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, perpendicularVector);
                        //bulletcopy2.transform.rotation = Quaternion.RotateTowards(gameObject.transform.rotation, targetRotation, 500000 * Time.deltaTime);

                        bulletcopy2.transform.Rotate(0, 0, angle);
                        Vector3 bulletVec2 = collider.transform.position - gameObject.transform.position;


                        Rigidbody2D bulletRigid2 = bulletcopy2.GetComponent<Rigidbody2D>();
                        bulletRigid2.velocity = Mathf.Abs(bulletSpeed2) * bulletVec2 * 0.01f;
                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임
                        headDamage_Accumulated += 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                        if (headDamage_Maximum < 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                        {
                            headDamage_Maximum = 0.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                        }
                        Tail_Player.GetInstance_Player().tailGaugeCnt++;
                    }
                }
            }

        }
    }


}
