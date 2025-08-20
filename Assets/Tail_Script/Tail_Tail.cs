using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class Tail_Tail : MonoBehaviour
{
    /// <summary>
    /// 필수 체크 
    public bool isEnemyTail;  // 적처치하여 생긴 적형상의 꼬리인지 
    /// </summary>
    /// 
    Animator animator;
    [HideInInspector] public bool isConnected;   // 현재 머리와 꼬리가 연결되었는지
    [HideInInspector] public GameObject head;
    [HideInInspector] public Tail_Player player;
    public int num;              // 자신이 몇번째 꼬리인지 인식표  처음 꼬리 = 0 
    [HideInInspector] public SpriteRenderer sprite;
    [HideInInspector] public SpringJoint2D springJoint;
    Vector3 pos;           // 꼬리의 위치좌표

    [HideInInspector] public Rigidbody2D rigid;
    Vector2 pos1;
    float xSpeed;
    float ySpeed;
    [HideInInspector] public float runSpeed;  // 이동속도, 스프링조인트 사용시 동작 X
    Vector2 subVec;   // 머리와 꼬리의 위치차이를 나타내는 벡터
    Vector2 subVec2;

    public float tailBaseDamage;
    [HideInInspector] public float despawnTime;  //디스폰 시간, 5초로 임의설정 변경가능
    [HideInInspector] public float despawnTimeSet;  //디스폰 시간, 5초로 임의설정 변경가능
    [HideInInspector] public float despawnTime_var;
    [HideInInspector] public float despawnTime_clearTime;
    float tailTotalDamage;
    [HideInInspector] public float tailDamage_Accumulated; // 꼬리로 입힌 누적데미지
    [HideInInspector] public float tailDamage_Maximum; // 꼬리로 입힌 최대데미지
    [HideInInspector] float x, y, z; // color 변환 계산용
    [HideInInspector] public bool isAOEHit;     // 광역공격 맞았을때
    [HideInInspector] public Vector3 realScale; // 초기생성시스케일
    [HideInInspector] public bool isNew; // 업적용, 새로운 오브젝트인지
    [HideInInspector] public bool isDurationOver; // 꼬리지속시간지났는지 확인
    [HideInInspector] public bool isEndTail; // 마지막 꼬리라면 크기 크게 하기위해서
    [HideInInspector] public bool isTailGrown; // 꼬리커진상태인지
    [HideInInspector] public float tailCountMaxFeverScale; // 꼬리MaxFever일때 크기 커지는 배수조정
    [HideInInspector] public bool sleepMode; // 꼬리 사라져서 Off 됐는지 
    [HideInInspector] public bool isMakedFromBag; // bag에서 눌러서 생긴 꼬리인지

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        springJoint = GetComponent<SpringJoint2D>();
        sprite = GetComponent<SpriteRenderer>();

    }
    private void Start()
    {
        if (isEnemyTail)
        {
            animator.SetBool("TailActive", false);
        }

        isNew = true;
        player = Tail_Player.GetInstance_Player();

        num = 99;   // 의미는 없는 임의의 큰숫자로 지정 (0~20 금지)

        pos = gameObject.transform.position;
        isConnected = false;
        despawnTime = 6;
        despawnTimeSet = despawnTime;
        realScale = gameObject.transform.lossyScale;
        StartCoroutine(StartTurnColor());
        tailCountMaxFeverScale = 1.5f;
        if(this.gameObject.layer == 25) // 25가 안맞는 상태
        {
            this.gameObject.layer = 24;
        }
    }
    private void Update()
    {
        if (sleepMode || isMakedFromBag)  // 꼬리 시간지나서 사라지고 이후 sleepMode 상황에서 다시 생성될때 혹은 가방에서 끄집어 올떄
        {
            sleepMode = false;
            isMakedFromBag = false;
            isNew = true;
            //player = Tail_Player.GetInstance_Player();
            num = 99;   // 의미는 없는 임의의 큰숫자로 지정 (0~20 금지)
            pos = gameObject.transform.position;
            isConnected = false;
            despawnTime = despawnTimeSet;
            realScale = gameObject.transform.lossyScale;
            StartCoroutine(StartTurnColor());
            tailCountMaxFeverScale = 1.5f;
            if (this.gameObject.layer == 25) // 25가 안맞는 상태
            {
                this.gameObject.layer = 24;
            }
        }

        if (num == player.num_var /*|| isDurationOver*/)  // 자신의 꼬리순서표와 떨어져야될 순서표가 일치하면 = 꼬리 떨어짐
        {
            //isDurationOver = false;
            isConnected = false;    //연결끊고
            springJoint.enabled = false; //스프링끊고
            springJoint.connectedBody = null; //스프링끊고2
            head = null;    // head 상태 초기화
            player.tail[player.tailCount - 1] = null;   //player의 꼬리 상태 초기화
            player.tailCost -= gameObject.GetComponent<Tail_TailData>().tailCost;

            rigid.velocity = new Vector2(rigid.velocity.x, rigid.velocity.y) * -1 / (10 + 10 * (Time.deltaTime) * (Time.deltaTime));    //꼬리 튕겨져 나가고
            player.num_var = 500;
            num = 1000;  // 한번떨어지면 num 90으로 설정
            player.tailCount--; //player의 꼬리 갯수 -1
        }
        if (num == 1000)  // num 1000일시 = 연결끊길시 , (despawnTime)초후 디스폰
        {
            despawnTime_var += Time.deltaTime;
            Color normalColor = new Color(1, 1f, 1f, 1f);
            Color clearColor = new Color(1, 1f, 1f, (0.2f));
            if (despawnTime_var < 1)
            {
                gameObject.GetComponent<SpriteRenderer>().color = normalColor;
            }
            else
            {
                if (despawnTime - despawnTime_var - despawnTime_clearTime > 3f - despawnTime_var / 2)  // 깜빡임 표현
                {
                    gameObject.GetComponent<SpriteRenderer>().color = normalColor;
                    despawnTime_clearTime += Time.deltaTime * 20;
                }
                else
                {
                    gameObject.GetComponent<SpriteRenderer>().color = clearColor;
                    despawnTime_clearTime = 0;
                }
            }

            if (despawnTime < despawnTime_var)
            {
                sleepMode = true;
                despawnTime_clearTime = 0;
                gameObject.SetActive(false);
            }
        }
        else
        {
            despawnTime = despawnTimeSet;
        }

        if (this.gameObject.layer == 25) // 꼬리 공격후 0.2초 무적 상태인데  꼬리 활성화 시간동안 매우짧은 시간동안 꼬리공격 중복되는거 방지 
        {
            tailBaseDamage = 0; // 꼬리 공격후 0.2초 무적 상태인데  꼬리 활성화 시간동안 매우짧은 시간동안 꼬리공격 중복되는거 방지 
        }
        else
        {
            tailBaseDamage = 10;
        }

        if (num == player.tailCount - 1)// 제일끝 꼬리 스케일 키우기
        {
            if (!isTailGrown)

            {
                isTailGrown = true;
                if (gameObject.transform.localScale.x >= 5)  //꼬리 스케일 크기에 따라 차등
                {
                    gameObject.transform.localScale += 4 * player.scaleChange * tailCountMaxFeverScale;
                }
                else if (gameObject.transform.localScale.x < 5 && gameObject.transform.localScale.x >= 4)
                {
                    gameObject.transform.localScale += 3.2f * player.scaleChange * tailCountMaxFeverScale;
                }
                else if (gameObject.transform.localScale.x < 4 && gameObject.transform.localScale.x >= 3)
                {
                    gameObject.transform.localScale += 2.4f * player.scaleChange * tailCountMaxFeverScale;
                }
                else if (gameObject.transform.localScale.x < 3 && gameObject.transform.localScale.x >= 2)
                {
                    gameObject.transform.localScale += 1.6f * player.scaleChange * tailCountMaxFeverScale;
                }
                else if (gameObject.transform.localScale.x < 2 && gameObject.transform.localScale.x >= 1)
                {
                    gameObject.transform.localScale += 0.8f * player.scaleChange * tailCountMaxFeverScale;
                }
                else if (gameObject.transform.localScale.x < 1)
                {
                    gameObject.transform.localScale += 0.4f * player.scaleChange * tailCountMaxFeverScale;
                }
                gameObject.transform.localScale += player.scaleChange;
            }
        }
        if (num != player.tailCount - 1)
        {
            isTailGrown = false;
            gameObject.transform.localScale = realScale;
        }

        //if (isEndTail && !isTailGrown)  // 제일끝 꼬리 스케일 키우기
        //{
        //    isTailGrown = true;
        //    gameObject.transform.localScale += player.scaleChange;
        //}
        //if (!isEndTail)
        //{
        //    isTailGrown = false;
        //    gameObject.transform.localScale = realScale;
        //}

        // 꼬리 Max Fever 데미지 효과
        tailBaseDamage = player.tailMaxFeverDamage;
        if (player.tailCount == player.tailMaxCount) //꼬리 Max일때 크기 증가
        {
            tailCountMaxFeverScale = 1.5f;
        }
        else
        {
            tailCountMaxFeverScale = 1;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {

        }
        if (collision.gameObject.CompareTag("Enemy"))
        {

        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && (player.tailCount < player.tailMaxCount))
        {
            if (!sleepMode && !isMakedFromBag) //해당 모드 해제되고 들어가게
            {
                player = collision.GetComponent<Tail_Player>();
                if (player.tailCount < 1)
                {
                    head = collision.gameObject;
                    player.tailCount++;
                    player.tail[0] = gameObject;
                    isConnected = true;
                    num = player.tailCount - 1;
                    despawnTime_var = 0;
                    if (player.isEnchanted == true)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
                    }
                    else
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                    }

                    springJoint.enabled = true;
                    springJoint.connectedBody = head.GetComponent<Rigidbody2D>();
                    springJoint.distance = 2.2f;
                    player.headEnhance_point += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().headEnhance_var;
                    player.tailEnhance_point += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().tailEnhance_var;
                    player.speedEnhance_pointA += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_A;
                    player.speedEnhance_pointB += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_B;
                    player.speedEnhance_pointC += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_C;
                    player.tailCost += gameObject.GetComponent<Tail_TailData>().tailCost;

                    if (isEnemyTail)
                    {
                        animator.SetBool("TailActive", true);
                    }
                }
                else if (player.tailCount >= 1 && !isConnected)
                {
                    head = player.tail[player.tailCount - 1].gameObject;
                    player.tailCount++;
                    player.tail[player.tailCount - 1] = gameObject;
                    gameObject.transform.position = player.tail[player.tailCount - 2].transform.position;
                    isConnected = true;
                    num = player.tailCount - 1;
                    despawnTime_var = 0;
                    if (player.isEnchanted == true)
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
                    }
                    else
                    {
                        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                    }
                    springJoint.enabled = true;
                    springJoint.connectedBody = head.GetComponent<Rigidbody2D>();
                    player.headEnhance_point += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().headEnhance_var;
                    player.tailEnhance_point += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().tailEnhance_var;
                    player.speedEnhance_pointA += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_A;
                    player.speedEnhance_pointB += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_B;
                    player.speedEnhance_pointC += player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_C;
                    if (player.tailEnhance_var == 1)
                    {
                        player.tail[player.tailCount - 2].transform.localScale = realScale;
                        player.tail[player.tailCount - 1].transform.localScale += player.scaleChange;
                    }
                    player.tailCost += gameObject.GetComponent<Tail_TailData>().tailCost;
                    if (isEnemyTail)
                    {
                        animator.SetBool("TailActive", true);
                    }
                }
            }
        }

        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("EnemyBoss"))
        {
            //if (/*player.isEnchanted == false*/false)
            //{
            //    return; // 임시 지정, 꼬리 공격 안당하게

            //    if (isConnected == true)
            //    {
            //        if (collision.gameObject.GetComponent<Tail_EnemyController>().EnemyAtkGrade == 1)
            //        {
            //            if (head != null)  // 꼬리연결시 적과 충돌할때, 아이템x
            //            {
            //                player.headEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().headEnhance_var;
            //                player.tailEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().tailEnhance_var;
            //                player.speedEnhance_pointA -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_A;
            //                player.speedEnhance_pointB -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_B;
            //                player.speedEnhance_pointC -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_C;
            //                if (player.tailEnhance_point >= 3)  // 꼬리강화시
            //                {
            //                    if (player.tailEnhance_var == 1)
            //                    {
            //                        player.tail[player.tailCount - 2].transform.localScale += player.scaleChange;
            //                        player.tail[player.tailCount - 1].transform.localScale = realScale;
            //                    }
            //                }
            //                else
            //                {
            //                    player.tail[player.tailCount - 1].transform.localScale = realScale;
            //                    player.isTailEnhance = false;
            //                    player.tailEnhance_var = 0;
            //                }

            //                player.tail[player.tailCount - 1] = null;
            //                player.tailCount--;
            //                player.num_var = player.tailCount;
            //                for (int i = 0; i < player.tailCount; i++)
            //                {
            //                    player.tail[i].gameObject.layer = 25;

            //                }
            //                TurnColor();
            //                Invoke("OffDamaged", 2);

            //                //player.gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(3);  // 꼬리 적과 충돌시 플레이서 3데미지 (실험중)
            //                //player.tailCost -= gameObject.GetComponent<Tail_TailData>().tailCost;
            //            }
            //        }
            //        else if (collision.gameObject.GetComponent<Tail_EnemyController>().EnemyAtkGrade >= 2)
            //        {
            //            int enemyAtkGrade = collision.gameObject.GetComponent<Tail_EnemyController>().EnemyAtkGrade;
            //            if (head != null)
            //            {
            //                for (int i = player.tailCount - 1; i >= player.tailCount - enemyAtkGrade; i--)
            //                {
            //                    float X = Random.Range(-60, 61);      // 꼬리 탈락시 퍼지는 속도벡터(조정가능)
            //                    float Y = Random.Range(-60, 61);
            //                    if (player.tailEnhance_var == 1)
            //                    {
            //                        player.tail[i].gameObject.GetComponent<Tail_Tail>().transform.localScale = player.tail[i].gameObject.GetComponent<Tail_Tail>().realScale;
            //                        player.tailEnhance_var = 0;
            //                    }

            //                    //player.tailCost -= player.tail[i].GetComponent<Tail_TailData>().tailCost;
            //                    player.headEnhance_point -= player.tail[i].gameObject.GetComponent<Tail_TailData>().headEnhance_var;
            //                    player.tailEnhance_point -= player.tail[i].gameObject.GetComponent<Tail_TailData>().tailEnhance_var;
            //                    player.speedEnhance_pointA -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_A;
            //                    player.speedEnhance_pointB -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_B;
            //                    player.speedEnhance_pointC -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_C;

            //                    player.tail[i].gameObject.GetComponent<Tail_Tail>().isConnected = false;
            //                    player.tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.enabled = false;
            //                    player.tail[i].gameObject.GetComponent<Tail_Tail>().num = 90;
            //                    player.tail[i].gameObject.GetComponent<Tail_Tail>().rigid.velocity = new Vector2(rigid.velocity.x + X, rigid.velocity.y + Y) * -1 / (3 + 10 * (Time.deltaTime) * (Time.deltaTime));
            //                    player.tail[i] = null;
            //                }
            //                player.tailCount -= enemyAtkGrade;
            //                for (int i = 0; i < player.tailCount; i++)
            //                {
            //                    player.tail[i].gameObject.layer = 25;

            //                }
            //                TurnColor();
            //                Invoke("OffDamaged", 2);
            //                //player.gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(3);  // 꼬리 적과 충돌시 플레이서 3데미지 (실험중)
            //                //player.tailCost -= gameObject.GetComponent<Tail_TailData>().tailCost;
            //            }
            //        }
            //    }
            //}

            if (true)// 꼬리 충돌시 꼬리강화 아이템 있을때,    꼬리강화 상태일땐, 차지어택(꼬리공격후 데미지 여유분만큼 충전해서 다음 공격에 사용됨) 활성화
            {
                if (num == player.tailCount - 1)    //   자기가 마지막 꼬리일때만 공격가능, 공격시 연결해제
                {
                    if (player.isEnchanted_var == 1 && num < 50)
                    {
                        player.isEnchanted_var = 1;
                        if (player.tailEnhance_var == 1)  //꼬리강화 상태일때 (Iron tail 스택3이상일때)
                        {
                            if (player.tailEnhance_point >= 3 && player.tailEnhance_point < 4)
                            {
                                tailTotalDamage = 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 4 && player.tailEnhance_point < 5)
                            {
                                tailTotalDamage = 1.2f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 5 && player.tailEnhance_point < 6)
                            {
                                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 6)
                            {
                                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));

                                GameObject shockWave = Instantiate(player.shockWave, gameObject.transform.position, transform.rotation);    // 강화 6이상시 광역공격 시전
                                shockWave.GetComponent<Tail_ShockWave>().waveDamage = 0.8f * tailTotalDamage;
                            }
                        }
                        else if (player.tailEnhance_var == 0)       //  ★ 아무것도 없으면 이거 데미지 들어감
                        {
                            tailTotalDamage = 0.01f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 2.0f * (1.5f + player.tailCount));
                        }
                        ///////////////////////////////////////////////////////////////////////////////////////////////////////

                        if (collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack >= 1) // 몬스터에 스택이 존재시 스택 마다 15% 추가 데미지
                        {
                            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail
                                (tailTotalDamage * (1 + 0.15f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack));
                            collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack = 0;
                            GameObject boomCopy = Instantiate(player.boomEffect, gameObject.transform.position, transform.rotation);
                            //boomCopy.transform.localScale += new Vector3(0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack,
                            //    0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack, 1);
                        }
                        else // 몬스터 스택 존재 x // 일반 데미지
                        {
                            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail(tailTotalDamage);
                        }
                        player.tailDamage_Accumulated += tailTotalDamage;

                        /////////////////////////////////////////////////////////////////////////////////////////////////////////

                        if (tailDamage_Maximum < tailTotalDamage)
                        {
                            player.tailDamage_Maximum = tailTotalDamage;
                        }
                        ///////////////////////////////////////////////////////////////////////////////////////////////////////////

                        for (int i = 0; i < player.tailCount - 1; i++)// 적공격시 0.2초동안 무ㅡ적?  끝 꼬리는 layer 안 변하게 수정
                        {
                            player.tail[i].gameObject.layer = 25;

                        }
                        StartCoroutine(OffDamaged());
                        //Invoke("OffDamaged", 0.2f);

                        for (int i = 0; i < player.tailCount; i++)  //충돌시 튕겨나가는 속도
                        {
                            player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity = player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity * -2.5f;

                        }
                        //ReTurnColor();
                        //Invoke("TailEnchantOff", 0.05f);


                        // 공격후 꼬리 탈락
                        //player.headEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().headEnhance_var;
                        //player.tailEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().tailEnhance_var;
                        //player.speedEnhance_pointA -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_A;
                        //player.speedEnhance_pointB -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_B;
                        //player.speedEnhance_pointC -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_C;


                        //if (player.tailEnhance_point >= 3)  // 꼬리강화시
                        //{
                        //    if (player.tailEnhance_var == 1)
                        //    {
                        //        player.tail[player.tailCount - 2].transform.localScale += player.scaleChange;
                        //        player.tail[player.tailCount - 1].transform.localScale = realScale;
                        //    }
                        //}
                        //else
                        //{
                        //    player.tail[player.tailCount - 1].transform.localScale = realScale;
                        //    player.isTailEnhance = false;
                        //    player.tailEnhance_var = 0;
                        //}

                        player.tail[player.tailCount - 1] = null;
                        player.num_var = player.tailCount - 1;  // 떨어질 꼬리 넘버
                        //player.tailCost -= gameObject.GetComponent<Tail_TailData>().tailCost;

                        player.audioController.PlaySound("TAILATTACK1");
                    }
                }
            }
            ////////////////////
            // 꼬리 차지 공격 SecondAttack (데미지 여분 계속 공격 가능) 잠시 비활성화 20230610
            //////////////////////
            ///
            //else   // 꼬리 충돌시 꼬리강화 아이템 있을때,    꼬리강화 상태일땐, 차지어택(꼬리공격후 데미지 여유분만큼 충전해서 다음 공격에 사용됨) 활성화
            //{
            //    if (player.isEnchanted_var == 1 && num < 50)
            //    {
            //        player.isEnchanted_var = 0;
            //        if (player.tailEnhance_var == 1 && player.isTailSecondAttack == false)  //꼬리강화 상태이고, 첫번째공격이 아니라면,
            //        {
            //            if(player.tailEnhance_point >=3 && player.tailEnhance_point < 4)
            //            {
            //                tailTotalDamage = 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y))) *
            //                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
            //            (1 + 3f * (2 + player.tailCount));
            //                player.tailAttackCA = tailTotalDamage;
            //            }
            //            else if(player.tailEnhance_point >= 4 && player.tailEnhance_point < 5)
            //            {
            //                tailTotalDamage = 1.2f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y))) *
            //                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
            //            (1 + 3f * (2 + player.tailCount));
            //                player.tailAttackCA = tailTotalDamage;
            //            }
            //            else if(player.tailEnhance_point >= 5 && player.tailEnhance_point < 6)
            //            {
            //                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y))) *
            //                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
            //            (1 + 3f * (2 + player.tailCount));
            //                player.tailAttackCA = tailTotalDamage;
            //            }
            //            else if (player.tailEnhance_point >= 6 )
            //            {
            //                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y))) *
            //                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
            //            (1 + 3f * (2 + player.tailCount));
            //                player.tailAttackCA = tailTotalDamage;

            //                GameObject shockWave = Instantiate(player.shockWave, gameObject.transform.position, transform.rotation);    // 강화 6이상시 광역공격 시전
            //                shockWave.GetComponent<Tail_ShockWave>().waveDamage = 0.8f * tailTotalDamage;
            //            }
            //        }
            //        else if (player.tailEnhance_var == 0 && player.isTailSecondAttack == false)
            //        {
            //            tailTotalDamage = 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y))) *
            //                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
            //                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
            //            (1 + 2.0f * (1.5f + player.tailCount));                    
            //            player.tailAttackCA = 0;
            //        }
            //        else if(player.isTailSecondAttack == true)
            //        {
            //            tailTotalDamage = player.tailAttackCA;
            //        }
            //        ///////////////////////////////////////////////////////////////////////////////////////////////////////

            //        if(collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack >= 1) // 몬스터에 스택이 존재시 스택 마다 15% 추가 데미지
            //        {
            //            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail
            //                (tailTotalDamage*(1+0.15f* collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack));
            //            collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack = 0;
            //            GameObject boomCopy = Instantiate(player.boomEffect, gameObject.transform.position, transform.rotation);
            //            //boomCopy.transform.localScale += new Vector3(0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack,
            //            //    0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack, 1);
            //        }
            //        else // 몬스터 스택 존재 x // 일반 데미지
            //        {
            //            collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail(tailTotalDamage);
            //        }                      
            //        player.tailDamage_Accumulated += tailTotalDamage;

            //        /////////////////////////////////////////////////////////////////////////////////////////////////////////

            //        if (tailDamage_Maximum < tailTotalDamage)
            //        {
            //            player.tailDamage_Maximum = tailTotalDamage;
            //        }
            //        ///////////////////////////////////////////////////////////////////////////////////////////////////////////

            //        if (player.tailAttackCA <= collision.gameObject.GetComponent<Tail_EnemyController>().EnemyCurrentHp)
            //        {
            //            player.isTailSecondAttack = false;
            //            for (int i = 0; i < player.tailCount; i++)// 적공격시 0.2초동안 무ㅡ적? 
            //            {
            //                player.tail[i].gameObject.layer = 25;

            //            }
            //            Invoke("OffDamaged", 0.2f);

            //            for (int i = 0; i < player.tailCount; i++)  //충돌시 튕겨나가는 속도
            //            {
            //                player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity = player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity * -1.5f;
            //            }
            //            ReTurnColor();
            //            Invoke("TailEnchantOff", 0.05f);
            //        }
            //        else 
            //        {
            //            if (player.tailEnhance_var == 1 && Tail_GameManager.isTailChargeAttackUnlock == true) // 꼬리 강화 상태일 때만 charge 유지
            //            {
            //                player.isEnchanted_var = 1;
            //                player.isTailSecondAttack = true;
            //                player.tailAttackCA = player.tailAttackCA - collision.gameObject.GetComponent<Tail_EnemyController>().EnemyCurrentHp;
            //            }
            //            else
            //            {
            //                player.isTailSecondAttack = false;
            //            }
            //        }
            //    }
            //}
        }
        if (collision.gameObject.CompareTag("HitBox"))
        {
            if (true)// 꼬리 충돌시 꼬리강화 아이템 있을때,    꼬리강화 상태일땐, 차지어택(꼬리공격후 데미지 여유분만큼 충전해서 다음 공격에 사용됨) 활성화
            {
                if (num == player.tailCount - 1)    //   자기가 마지막 꼬리일때만 공격가능, 공격시 연결해제
                {
                    if (player.isEnchanted_var == 1 && num < 50)
                    {
                        player.isEnchanted_var = 1;
                        if (player.tailEnhance_var == 1)  //꼬리강화 상태일때 (Iron tail 스택3이상일때)
                        {
                            if (player.tailEnhance_point >= 3 && player.tailEnhance_point < 4)
                            {
                                tailTotalDamage = 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 4 && player.tailEnhance_point < 5)
                            {
                                tailTotalDamage = 1.2f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 5 && player.tailEnhance_point < 6)
                            {
                                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));
                            }
                            else if (player.tailEnhance_point >= 6)
                            {
                                tailTotalDamage = 1.4f * 1.8f * 0.001f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 3f * (2 + player.tailCount));

                                GameObject shockWave = Instantiate(player.shockWave, gameObject.transform.position, transform.rotation);    // 강화 6이상시 광역공격 시전
                                shockWave.GetComponent<Tail_ShockWave>().waveDamage = 0.8f * tailTotalDamage;
                            }
                        }
                        else if (player.tailEnhance_var == 0)       //  ★ 아무것도 없으면 이거 데미지 들어감
                        {
                            tailTotalDamage = 0.01f * tailBaseDamage * (50 + Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y))) *
                                 (10 + (float)Math.Sqrt(Mathf.Abs((float)Math.Sqrt((rigid.velocity.x) * (rigid.velocity.x)
                                + (rigid.velocity.y) * (rigid.velocity.y)))))) *
                            (1 + 2.0f * (1.5f + player.tailCount));
                        }
                        ///////////////////////////////////////////////////////////////////////////////////////////////////////

                        //if (collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack >= 1) // 몬스터에 스택이 존재시 스택 마다 15% 추가 데미지
                        //{
                        //    collision.gameObject.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail
                        //        (tailTotalDamage * (1 + 0.15f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack));
                        //    collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack = 0;
                        //    GameObject boomCopy = Instantiate(player.boomEffect, gameObject.transform.position, transform.rotation);
                        //    //boomCopy.transform.localScale += new Vector3(0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack,
                        //    //    0.5f * collision.transform.GetChild(0).GetComponent<Tail_DamageStack>().boomStack, 1);
                        //}
                        collision.gameObject.transform.parent.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail(tailTotalDamage);

                        //else // 몬스터 스택 존재 x // 일반 데미지
                        //{     
                        //    collision.gameObject.transform.parent.GetComponent<Tail_DamageController>()?.EnemyOnDamageWithTail(tailTotalDamage);
                        //}
                        player.tailDamage_Accumulated += tailTotalDamage;

                        /////////////////////////////////////////////////////////////////////////////////////////////////////////

                        if (tailDamage_Maximum < tailTotalDamage)
                        {
                            player.tailDamage_Maximum = tailTotalDamage;
                        }
                        ///////////////////////////////////////////////////////////////////////////////////////////////////////////

                        for (int i = 0; i < player.tailCount - 1; i++)// 적공격시 0.2초동안 무ㅡ적?  끝 꼬리는 layer 안 변하게 수정
                        {
                            player.tail[i].gameObject.layer = 25;

                        }
                        StartCoroutine(OffDamaged());
                        //Invoke("OffDamaged", 0.2f);

                        for (int i = 0; i < player.tailCount; i++)  //충돌시 튕겨나가는 속도
                        {
                            player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity = player.tail[i].gameObject.GetComponent<Rigidbody2D>().velocity * -1.5f;
                        }
                        //ReTurnColor();
                        //Invoke("TailEnchantOff", 0.05f);


                        // 공격후 꼬리 탈락
                        //player.headEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().headEnhance_var;
                        //player.tailEnhance_point -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().tailEnhance_var;
                        //player.speedEnhance_pointA -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_A;
                        //player.speedEnhance_pointB -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_B;
                        //player.speedEnhance_pointC -= player.tail[player.tailCount - 1].GetComponent<Tail_TailData>().speedEnhance_C;


                        //if (player.tailEnhance_point >= 3)  // 꼬리강화시
                        //{
                        //    if (player.tailEnhance_var == 1)
                        //    {
                        //        player.tail[player.tailCount - 2].transform.localScale += player.scaleChange;
                        //        player.tail[player.tailCount - 1].transform.localScale = realScale;
                        //    }
                        //}
                        //else
                        //{
                        //    player.tail[player.tailCount - 1].transform.localScale = realScale;
                        //    player.isTailEnhance = false;
                        //    player.tailEnhance_var = 0;
                        //}

                        player.tail[player.tailCount - 1] = null;
                        player.num_var = player.tailCount - 1;  // 떨어질 꼬리 넘버
                        //player.tailCost -= gameObject.GetComponent<Tail_TailData>().tailCost;
                    }
                }
            }

        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            rigid.velocity = new Vector2(rigid.velocity.x, rigid.velocity.y) * -1 / (3 + 10 * (Time.deltaTime) * (Time.deltaTime));

        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerColliderA"))  // 자석 효과
        {
            if (!isConnected) //연결 끊겨있을때만 적용
            {
                this.rigid.velocity = new Vector2(1 / Math.Abs(collision.transform.position.x - this.transform.position.x) * (collision.transform.position.x - this.transform.position.x)
                    , 1 / Math.Abs(collision.transform.position.y - this.transform.position.y) * (collision.transform.position.y - this.transform.position.y));
            }
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerColliderA"))  // 자석 효과
        {
            if (!isConnected) //연결 끊겨있을때만 적용
            {
                this.rigid.velocity = new Vector2(0, 0);
            }
        }
    }

    IEnumerator SubVector()
    {
        subVec = head.transform.position - transform.position;

        yield break;
    }
    IEnumerator Move()
    {
        if (Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) >= 1.5f)
        {
            rigid.velocity = subVec * runSpeed;
        }
        //if (Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) >= 1.5f && Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) < 3.0f)
        //{
        //    //rigid.velocity = subVec * runSpeed;
        //    rigid.AddForce(subVec * 1f);
        //}
        //else if (Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) >= 3.0f && Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) < 5.0f)
        //{
        //    //rigid.velocity = subVec * runSpeed;
        //    rigid.AddForce(subVec * 0.5f);
        //}
        //else if (Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) >= 5.0f && Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) < 10.0f)
        //{
        //    //rigid.velocity = subVec * runSpeed;
        //    rigid.AddForce(subVec * 0.1f);
        //}
        //else if (Math.Sqrt(((subVec.x) * (subVec.x) + (subVec.y) * (subVec.y))) >= 10.0f)
        //{
        //    //rigid.velocity = subVec * runSpeed;
        //    rigid.AddForce(subVec * 0.02f);
        //}
        else
        {
            rigid.velocity = Vector2.zero;
        }
        yield break;
    }

    //void OffDamaged()
    //{
    //    for (int i = 0; i < player.tailCount; i++)
    //    {
    //        player.tail[i].gameObject.layer = 24;
    //    }
    //    //spriteRender.color = new Color(1, 1, 1, 1);
    //}
    IEnumerator OffDamaged()
    {
        yield return new WaitForSeconds(0.2f);
        for (int i = 0; i < player.tailCount; i++)
        {
            player.tail[i].gameObject.layer = 24;

        }
        yield break;
    }
    //void OffDamaged()
    //{

    //    gameObject.layer = 24;

    //}
    void TurnColor()
    {
        gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0.9f, 0.02f, 0.5f);

        Invoke("ReTurnColor", 1f);
    }
    //void TurnColor()
    //{
    //    for (int i = 0; i < player.tailCount; i++)
    //    {
    //        player.tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 0.9f, 0.02f, 0.5f);
    //    }
    //    Invoke("ReTurnColor", 1f);
    //}
    void ReTurnColor()
    {
        for (int i = 0; i < player.tailCount; i++)
        {
            player.tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        }
    }

    void TailEnchantOff()
    {
        player.isEnchanted = false;
    }

    IEnumerator StartTurnColor()  // 1초동안 꼬리 색깔변화 (인식하기 쉽게?)
    {
        int i = 0;
        while (i < 20)
        {
            x = Random.Range(10, 101);
            y = Random.Range(10, 101);
            z = Random.Range(10, 101);
            sprite.color = new Color(0.01f * x, 0.01f * y, 0.01f * z, 1);
            i++;
            yield return new WaitForSeconds(0.05f);
        }
        sprite.color = new Color(1, 1, 1, 1);
        yield break;
    }

    public IEnumerator AOEHit()         // 꼬리가 범위공격 맞았을때인데 현재 안씀
    {
        for (int i = player.tailCount - 1; i >= player.AOEHitNum; i--)
        {
            float X = Random.Range(-60, 61);      // 꼬리 탈락시 퍼지는 속도벡터(조정가능)  값 낮게 설정시 퍼져 나가는 거리, 속도 감소 (-30,31)
            float Y = Random.Range(-60, 61);
            if (player.tailEnhance_var == 1)
            {
                player.tail[i].gameObject.GetComponent<Tail_Tail>().transform.localScale = player.tail[i].gameObject.GetComponent<Tail_Tail>().realScale;
                player.tailEnhance_var = 0;
            }
            gameObject.layer = 24;
            player.tailCost -= player.tail[i].GetComponent<Tail_TailData>().tailCost;
            player.headEnhance_point -= player.tail[i].gameObject.GetComponent<Tail_TailData>().headEnhance_var;
            player.tailEnhance_point -= player.tail[i].gameObject.GetComponent<Tail_TailData>().tailEnhance_var;
            player.speedEnhance_pointA -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_A;
            player.speedEnhance_pointB -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_B;
            player.speedEnhance_pointC -= player.tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_C;

            player.tail[i].gameObject.GetComponent<Tail_Tail>().isConnected = false;
            player.tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.enabled = false;
            player.tail[i].gameObject.GetComponent<Tail_Tail>().num = 1000;
            player.tail[i].gameObject.GetComponent<Tail_Tail>().rigid.velocity = new Vector2(rigid.velocity.x + X, rigid.velocity.y + Y) * -1 / (3 + 10 * (Time.deltaTime) * (Time.deltaTime));

            player.tail[i] = null;
            player.tail[i].GetComponent<Tail_Tail>().head = null;
        }
        player.gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(3);  // 꼬리 적과 충돌시 플레이서 3데미지 (실험중)

        yield return new WaitForSeconds(0);
        yield break;
    }

}
