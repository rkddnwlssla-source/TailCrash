using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;
using Random = UnityEngine.Random;

public class Tail_Player : Tail_DamageController
{
    Rigidbody2D rigid;
    Tail_SceneControl sceneControl;
    Tail_GameManager GameManager;

    Animator animator;
    public float xSpeed;  // X축 속도계산용
    public float ySpeed;
    public float xSpeedVar;
    public float ySpeedVar;

    public float runSpeed;    // 전체적인 이동 속도
    public float acceleration;   // 정지시 자동 감속에 사용
    [HideInInspector] public bool isCrash; // player crash enemy or wall -> stop and can't controll a few millsecond - 20231109현재사용안함
    [HideInInspector] public bool bMonsterCrash; // 적 부딪힐시 밀리는 중 시간? 무적시간? 일때 On
    [HideInInspector] public float crashTime;  // 충돌시 멈추는 시간
    [HideInInspector] SpriteRenderer sprite;
    [HideInInspector] BoxCollider2D collider;

    //Attack
    public float attackRange;   // 공격사정거리
    float attackRange_var;   // 공격사정거리 저장용
    GameObject bullet1;
    GameObject bullet2;
    [HideInInspector] public GameObject shockWave;
    [HideInInspector] public GameObject boomEffect;
    public float coolTime;   // 공격 쿨타임
    private float currentTime;
    public float attackDamage;
    float[] drag_var = new float[50]; // drag 배열 꼬리 마다 다르게 설정(늘어날수록 작게)
    float[] mass_var = new float[50]; // mass 배열 꼬리 마다 다르게 설정(늘어날수록 작게)
    [HideInInspector] public int combo; // 공격 콤보
    [HideInInspector] public float tailAttackCA; // 꼬리공격 Charging amount  , 꼬리공격에 충전되는 데미지량
    [HideInInspector] public bool isTailSecondAttack; // 꼬리공격하고 데미지남았으면 활성화


    // HP
    public float PlayerHp; // 플레이어 체력
    private float CurrentHp;


    // Dash Guage Bar
    private float PlayerDashPoint; // 플레이어 대쉬 게이지량 100 고정
    private float CurrentDashPoint;


    float EnemyDamage;  //적 데미지

    // Tail
    public int tailCount; // 현재 붙어있는 tail 수
    [HideInInspector] public int tailCountVal; // 현재 붙어있는 tail 저장용
    [HideInInspector] private int tailCount_var; // 현재 붙어있는 tail 수 저장용
    [HideInInspector] private int tailCount_var2; // 현재 붙어있는 tail 수 저장용2
    public GameObject[] tail;
    [HideInInspector] public int num_var;  // 꼬리 번호 계산용저장값 = 어떤꼬리 떨어트릴지 = tailcount -1
    [HideInInspector] public float timerTail; //꼬리타이머
    [HideInInspector] public int tailDurationStartNum;   // 꼬리지속시간시작꼬리수
    [HideInInspector] public int tailCount_Check;    //저장용
    public int tailMaxCount;    // 현재 보유 가능한 꼬리 최대 갯수
    Array tailDurationList;
    [HideInInspector] public float tailMaxFeverDamage;

    //Item
    [HideInInspector] public bool isEnchanted;  // 꼬리 공격 아이템 획득시 인챈트
    [HideInInspector] public int isEnchanted_var;   //  공격가능할시 1


    //buff
    [HideInInspector] public int headEnhance_point;  // 꼬리 획득시 머리 강화 스택
    [HideInInspector] public int tailEnhance_point;  // 꼬리 획득시 꼬리 강화 스택
    [HideInInspector] public int speedEnhance_pointA;  // 꼬리 획득시 속도 강화 스택
    [HideInInspector] public int speedEnhance_pointB;  // 꼬리 획득시 속도 강화 스택
    [HideInInspector] public int speedEnhance_pointC;  // 꼬리 획득시 속도 강화 스택

    [HideInInspector] public bool isSpeedEnhance;  // 현재 속도 강화중인지
    float angle;
    float x, y;
    [HideInInspector] public Vector3 scaleChange;  // 꼬리강화시 꼬리 커지는 상대비율
    [HideInInspector] public bool isTailEnhance;  // 현재 꼬리 강화중인지
    [HideInInspector] public int tailEnhance_var; // 꼬리강화관련

    [HideInInspector] public float headDamage_Accumulated; // 머리로 입힌 누적데미지
    [HideInInspector] public float headDamage_Maximum; // 머리로 입힌 최대데미지
    [HideInInspector] public float tailDamage_Accumulated; // 꼬리로 입힌 누적데미지
    [HideInInspector] public float tailDamage_Maximum; // 꼬리로 입힌 최대데미지

    [HideInInspector] public float tailCost;  // 현재 tailCost 합계
    float tailCost_var;  // 계산 저장용값
    [HideInInspector] public float tailCostDamage;  // cost 이용한 데미지 계산값 
    float tailCostDamage_var;  // 계산 저장용값
    int tailCostNum;  // 5단위로 테일 코스트 구분

    //Hit
    [HideInInspector] public int AOEHitNum;
    [HideInInspector] public bool isTailAOEHit;

    //UI  
    public ImgsFillDynamic PlayerHpBar;  // UI 표시되는 플레이어 HP 바
    public ImgsFillDynamic PlayerDashBar;  // UI 표시되는 플레이어 HP 바

    //PlayerCopy
    GameObject playerCopy;
    GameObject playerInstantiate1;
    GameObject playerInstantiate2;
    bool isCopy;
    float circleRadius = 2; //반지름
    float degree; //각도
    float circleSpeed = 90; //원운동 속도

    //Etc
    [HideInInspector] public int tailGaugeCnt;
    bool isItemGet1; // 아이템1먹었는지,, 사라질예정
    [HideInInspector] public float timer_tailActive; // 꼬리 공격 활성화 타이머
    [HideInInspector] public bool isTimer_tailActive; // 꼬리 공격 활성화 중인지
    Collider2D colliderEnemy;   // 적 꼬리 콜라이더 사용용도
    [HideInInspector] public bool isPlayerDie; // 플레이어 죽었는지


    //camera
    public Camera camera;
    float cameraSize;
    float timeElapsed;
    float timeDelay;

    //타오브젝트에서 Player 호출용
    public static Tail_Player tail_Player;
    public static Tail_Player GetInstance_Player() { return tail_Player; } // 다른 매니저에서 불러오는 함수 
    [HideInInspector] public int CurrentRound; // 현재 진행중인 스테이지 1-1 -> 1  , 1-2 -> 2 , 1-3 ->3,  2-3 -> 3

    int k;

    // 업적용
    [HideInInspector] public int playerTailGetCNT;   // 플레이어가 새로운 꼬리 획득갯수


    // Mobile
    public DynamicJoystick JoyStick;
    bool isDashActive;
    bool isTailActiveClick; // 꼬리 공격 활성화 버튼 눌렀는지
    Vector2 moveVector;
    float dashSpeed;    // 대쉬 속도 조절용
    float dashSpeed_PC;    // 대쉬 속도 PC Test 조절용 default = 1
    public float dashRushTime_Mobile; // 대쉬 급 발진 시간 0.05초 정도 예상 모바일 용으로 구분
    float dashRushTimeVal_Mobile; // 대쉬 급 발진 시간 저장용
    float dashRushTimeCoolTime_Mobile; // 대쉬 급발진 쿨타임 0.2초로 고정 
    public float dashRushTime; // 대쉬 급 발진 시간 0.05초 정도 예상
    float dashRushTimeVal; // 대쉬 급 발진 시간 저장용
    float dashRushTimeCoolTime; // 대쉬 급발진 쿨타임 0.2초로 고정 
    bool isDashOnce;//   대쉬 한번 급발진 누를때 한번만 나가게

    // 오브젝트 매니저 사용
    [HideInInspector] public Tail_ObjectManager objectManager;


    // Audio
    [HideInInspector] public Tail_AudioController audioController;

    private void Awake()
    {
        GameObject go = GameObject.Find("Player");
        tail_Player = go.GetComponent<Tail_Player>();
        GameObject audio = GameObject.Find("AudioController");
        audioController = audio.GetComponent<Tail_AudioController>();

        rigid = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        collider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();

        hp = PlayerHp;
        CurrentHp = PlayerHp;
        PlayerDashPoint = 100;
        CurrentDashPoint = 50;
        isCrash = false;
        isEnchanted = false;
        crashTime = 0;
        tailCount = 0;
        tailCount_var = 0;
        tailCount_var2 = 0;
        num_var = 500;   // 꼬리num과 비교하여 탈락시키는 값  = (tailcount -1으로 설정) 탈락시키지 않을경우  500
        CurrentRound = 1;
        currentTime = 0;
        tailEnhance_var = 0;
        tailCost = 0;
        tailCost_var = 0;
        tailCostDamage = 0;
        k = 1;
        AOEHitNum = 99;
        dashSpeed_PC = 1;
        dashRushTimeVal = dashRushTime;
        dashRushTimeCoolTime = 0.2f;
        dashRushTimeVal_Mobile = dashRushTime_Mobile;
        dashRushTimeCoolTime_Mobile = 0.2f;
        attackRange_var = attackRange;
        isPlayerDie = false;
        scaleChange = new Vector3(1f, 1f, 0);
        bullet1 = Resources.Load<GameObject>("Tail_Prefab/PlayerBullet1");
        bullet2 = Resources.Load<GameObject>("Tail_Prefab/PlayerBullet2");
        playerCopy = Resources.Load<GameObject>("Tail_Prefab/PlayerCopy");
        shockWave = Resources.Load<GameObject>("Tail_Prefab/ShockWave");
        boomEffect = Resources.Load<GameObject>("Tail_Prefab/Boom");

        if (Tail_Scene0Control.PlayerDamage_MasterOption != 0)
        {
            attackDamage = Tail_Scene0Control.PlayerDamage_MasterOption;
        }
    }

    private void Start()
    {
        sceneControl = Tail_SceneControl.GetInstance_SceneControl();          // sceneControl 가져옴 awake가아니라 start 에서 반드시사용
        GameManager = Tail_GameManager.GetInstance_GameManager();
        objectManager = Tail_ObjectManager.GetInstance_ObjectManager();
        Tail_GameManager.InputManager().KeyAction -= OnKeyBoard;
        Tail_GameManager.InputManager().KeyAction += OnKeyBoard;

        //PlayerHpBar = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.PlayerHpBar);
        //PlayerDashBar = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.PlayerDashBar);
        this.PlayerHpBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentHp / PlayerHp, false, 0.05f);  //Hp UI 표시
        this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, false, 1f);
        tailDurationStartNum = (int)Enum.Parse(typeof(TailDurationStart), TailDurationStart.tailDurationStartCount.ToString());
        tailDurationList = System.Enum.GetValues(typeof(TailDuration));

        switch (Tail_Scene0Control.PlayerSelectNum)
        {
            case 1: //cow
                animator.SetBool("cowSelect", true);
                animator.SetBool("pigSelect", false);
                animator.SetBool("catSelect", false);
                animator.SetBool("rabbitSelect", false);
                this.attackRange = 7.5f;                // 파라미터 나중에 CharacterParam.cs 로 만들어서 저장
                this.attackRange_var = attackRange;
                this.coolTime = 1.5f;
                this.attackDamage = 50 + Tail_Scene0Control.PlayerCowStatAtkUpgradeCount * 5;
                this.PlayerHp = 100 + Tail_Scene0Control.PlayerCowStatHpUpgradeCount * 10;
                hp = PlayerHp;
                CurrentHp = PlayerHp;
                this.runSpeed = 10;
                break;
            case 2:
                animator.SetBool("cowSelect", false);
                animator.SetBool("pigSelect", true);
                animator.SetBool("catSelect", false);
                animator.SetBool("rabbitSelect", false);
                break;
            case 3:
                animator.SetBool("cowSelect", false);
                animator.SetBool("pigSelect", false);
                animator.SetBool("catSelect", true);
                animator.SetBool("rabbitSelect", false);
                break;
            case 4: //rabbit
                animator.SetBool("cowSelect", false);
                animator.SetBool("pigSelect", false);
                animator.SetBool("catSelect", false);
                animator.SetBool("rabbitSelect", true);
                this.attackRange = 6;
                this.attackRange_var = attackRange;
                this.coolTime = 0.6f;
                this.attackDamage = 30 + Tail_Scene0Control.PlayerRabbitStatAtkUpgradeCount * 3;
                this.PlayerHp = 100 + Tail_Scene0Control.PlayerRabbitStatHpUpgradeCount * 10;
                hp = PlayerHp;
                CurrentHp = PlayerHp;
                this.runSpeed = 11;
                break;
            default:
                animator.SetBool("cowSelect", true);
                animator.SetBool("pigSelect", false);
                animator.SetBool("catSelect", false);
                animator.SetBool("rabbitSelect", false);
                break;
        }

    }
    private void Update()
    {
        //////////////////////////////////////////////
        ///Mobile
        /////////////////////////////////////////////
        if (Input.GetMouseButton(0) || Input.touchCount > 0)   // 마우스클릭이나 터치 입력이 감지되면
        {

            if (JoyStick.enabled == true)           // 자유이동
            {
                //if ((Mathf.Abs(JoyStick.Direction.x) + Mathf.Abs(JoyStick.Direction.y)) > 0.95)
                //{
                //xSpeedVar = (JoyStick.Direction.x);
                //ySpeedVar = (JoyStick.Direction.y);
                if ((Mathf.Abs(JoyStick.Direction.x) + Mathf.Abs(JoyStick.Direction.y)) > 0.05f)    // 이거 없으면 다른 버튼 클릭시 멈춰버림
                {
                    moveVector = new Vector2(JoyStick.Direction.x, JoyStick.Direction.y); // 성능 개미친듯이 잡아먹을텐데...
                }

                if ((isDashActive == true || Input.GetKey(KeyCode.LeftShift)) && CurrentDashPoint > 1/*&& Tail_GameManager.isDashUnlock*/)  // 대쉬입력시
                {
                    if (dashRushTime_Mobile > 0)        // 누를시 급가속
                    {
                        dashRushTime_Mobile -= Time.deltaTime;

                        //xSpeed = 1.5f * xSpeedVar;
                        //ySpeed = 1.5f * ySpeedVar;

                        dashSpeed = 1.8f + +dashRushTime_Mobile * 10;
                        //CurrentDashPoint -= 16.5f * Time.deltaTime;       // 50 기준 3초 정도사용시 다 쓰게 끔 16.5
                        CurrentDashPoint -= 60f * Time.deltaTime;       //모바일 기준 PC와 프레임 속도가 너무 다름, 4배 정도로 조정
                        this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);
                    }
                    else
                    {
                        //xSpeed = 1.5f * xSpeedVar;
                        //ySpeed = 1.5f * ySpeedVar;

                        dashSpeed = 1.8f;
                        //CurrentDashPoint -= 16.5f * Time.deltaTime;       // 50 기준 3초 정도사용시 다 쓰게 끔 16.5
                        CurrentDashPoint -= 60f * Time.deltaTime;       //모바일 기준 PC와 프레임 속도가 너무 다름, 4배 정도로 조정
                        this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);
                    }
                }
                else
                {
                    dashSpeed = 1f;
                }
            }
            else    // 조이스틱 입력 없을때
            {

                if (isDashActive == true && CurrentDashPoint > 1 /*&& Tail_GameManager.isDashUnlock*/)
                {
                    //xSpeed = 1.5f * xSpeedVar;
                    //ySpeed = 1.5f * ySpeedVar;
                    dashSpeed = 1.8f;

                    //CurrentDashPoint -= 16.5f * Time.deltaTime;       // 50 기준 1.5초 정도사용시 다 쓰게 끔 16.5
                    CurrentDashPoint -= 60f * Time.deltaTime;       //모바일 기준 PC와 프레임 속도가 너무 다름, 4배 정도로 조정
                    this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);
                }
                else
                {
                    //xSpeed = xSpeedVar;
                    //ySpeed = ySpeedVar;
                    dashSpeed = 1f;
                }
            }
        }
        else
        {
            {
                dashSpeed = 1f;
            }
        }
        if (!Input.GetKey(KeyCode.LeftShift) && !isDashActive)
        {
            if (dashRushTimeCoolTime_Mobile >= 0)       // 대쉬 급발진 쿨
            {
                dashRushTimeCoolTime_Mobile -= Time.deltaTime;
            }
            else
            {
                dashRushTimeCoolTime_Mobile = 0.1f;
                dashRushTime_Mobile = dashRushTimeVal_Mobile;
            }
        }


        if (rigid.velocity.x * rigid.velocity.x + rigid.velocity.y * rigid.velocity.y > 0.2f)
        {
            animator.SetBool("isWalk", true);
        }
        else
        {
            animator.SetBool("isWalk", false);
        }
        if (rigid.velocity.x < 0)
        {
            sprite.flipX = true;
        }
        else
        {
            sprite.flipX = false;

        }

        isEnchanted_var = 1;
        if (isTailActiveClick == true || timer_tailActive > 0)       // 버튼 누를시 게이지 채워진 상태면 꼬리공격활성화
        {
            isTailActiveClick = false;
            if (GameManager.tailActiveGaugeMiniActive >= 1 || timer_tailActive > 0)   // 게이지 스택이 1이상이거나 꼬리 활성화 중이면
            {
                if (timer_tailActive <= 0)
                {
                    GameManager.tailActiveGaugeMiniActive--; // 활성화 스택 1 감소
                    timer_tailActive = 7;       // 활성화 시간 7초로 
                    isTimer_tailActive = true;
                }
                if (timer_tailActive > 0)
                {
                    timer_tailActive -= Time.deltaTime;
                    isEnchanted = true;
                    isTailSecondAttack = false;
                    if (GameManager.tailActiveGaugeMiniActive == 1)
                    {
                        GameManager.TailActiveGaugePanelSmall1.SetActive(true);
                        GameManager.TailActiveGaugePanelSmall2.SetActive(false);
                    }
                    else if (GameManager.tailActiveGaugeMiniActive == 0)
                    {
                        GameManager.TailActiveGaugePanelSmall1.SetActive(false);
                        GameManager.TailActiveGaugePanelSmall2.SetActive(false);
                    }
                    isEnchanted_var = 1;
                    for (int i = 0; i < tailCount; i++)
                    {
                        if (tail[i] != null)
                        {
                            tail[i].gameObject.layer = 26;
                            tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
                        }
                    }
                }
            }

            if (timer_tailActive < 0)
            {
                isTimer_tailActive = false;
                isEnchanted = false;
                isTailSecondAttack = false;
                isEnchanted_var = 0;
                for (int i = 0; i < tailCount; i++)
                {
                    tail[i].gameObject.layer = 24;
                    tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                }
            }
        }

        //if (isTailActiveClick == true)       // 버튼 누를시 게이지 채워진 상태면 꼬리공격활성화
        //{
        //    isTailActiveClick = false;
        //    if (GameManager.tailActiveGaugeMiniActive >= 1)   // 게이지 스택이 1이상이면
        //    {
        //        if (isEnchanted == false || (isEnchanted == true && isTailSecondAttack == true))    // 두번 누르는거 방지, 강화안되어있거나, 꼬리차지공격활성화중이면
        //        {
        //            isEnchanted = true;
        //            isTailSecondAttack = false;
        //            if (GameManager.tailActiveGaugeMiniActive == 2)
        //            {
        //                GameManager.TailActiveGaugePanelSmall2.SetActive(false);
        //            }
        //            else if (GameManager.tailActiveGaugeMiniActive == 1)
        //            {
        //                GameManager.TailActiveGaugePanelSmall1.SetActive(false);
        //                GameManager.TailActiveGaugePanelSmall2.SetActive(false);
        //            }
        //            GameManager.tailActiveGaugeMiniActive--;
        //            isEnchanted_var = 1;
        //            tailAttackCA = 0;
        //            for (int i = 0; i < tailCount; i++)
        //            {
        //                tail[i].gameObject.layer = 26;
        //                tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        return;
        //    }
        //}



        if (CurrentHp != hp && CurrentHp > hp)   //체력 감소시
        {

            float dmg = CurrentHp - hp;
            CurrentHp = hp;
            this.PlayerHpBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentHp / PlayerHp, false, 0.5f);

            if (CurrentHp <= 0)
            {
                PlayerDie();
            }
        }
        if (CurrentDashPoint < 50 && !Input.GetKey(KeyCode.LeftShift) && isDashActive == false) //플레이어 대쉬 기능, 3초(33/100)간 사용가능 회복시간 5초(20/100)
        {
            //CurrentDashPoint += 10 * Time.deltaTime;
            CurrentDashPoint += 30 * Time.deltaTime; // 모바일 환경 고려 3배속
            this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);
        }

        if (!isPlayerDie)
        {
            switch (Tail_Scene0Control.PlayerSelectNum)
            {
                case 1: //Cow
                    BulletAttackFireBall();
                    break;
                case 2:
                    BulletAttackFireBall();
                    break;
                case 3:
                    BulletAttackFireBall();
                    break;
                case 4: //Rabbit
                    BulletAttackWindBall();
                    break;
                default:
                    BulletAttackFireBall();
                    break;
            }
        }

        currentTime -= Time.deltaTime;

        rigid.velocity = moveVector.normalized * dashSpeed * runSpeed * dashSpeed_PC;   //실질적으로 움직이는 속도 최종
                                                                                        //Vector2 runVector = new Vector2(xSpeed, ySpeed);
        /* rigid.velocity = runVector * runSpeed;  */           //실질적으로 움직이는 속도 최종

        if (isCrash == true)   // 충돌시 조작 멈춤 -> 감속 없애고 동작하는지 몰?름
        {
            if (crashTime > 0.5f)
            {
                isCrash = false;
                crashTime = 0;
            }
            else
            {
                crashTime += Time.deltaTime;
            }
        }

        if (tailEnhance_point >= 3)  // 꼬리 강화스택이 3이상일시
        {
            isTailEnhance = true;
            if (isTailEnhance == true && tailEnhance_var == 0)
            {
                scaleChange = new Vector3(0.5f, 0.5f, 0);
                tail[tailCount - 1].transform.localScale += scaleChange;
                tailEnhance_var = 1;
            }
        }
        if (speedEnhance_pointA >= 1 && speedEnhance_pointB >= 1 && speedEnhance_pointC >= 1 && isSpeedEnhance == false)  // 속도 강화스택이 3이상일시
        {
            isSpeedEnhance = true;
            gameObject.transform.GetChild(0).gameObject.SetActive(true); // 파티클 시스템 On
            runSpeed = runSpeed * 1.6f;
        }
        else if ((speedEnhance_pointA < 1 || speedEnhance_pointB < 1 || speedEnhance_pointC < 1) && isSpeedEnhance == true)
        {
            isSpeedEnhance = false;
            gameObject.transform.GetChild(0).gameObject.SetActive(false); // 파티클 시스템 Off
            runSpeed = runSpeed / 1.6f;
        }

        if (tailCount_var != tailCount)  // 꼬리수에 따른 꼬리 저항, 무게 변경
        {
            tailCount_var = tailCount;
            drag_var[0] = 3.5f - tailCount * 0.1f; // 전체 꼬리 개수에 따라 첫 꼬리 drag 작아지게
            mass_var[0] = 0.5f - tailCount * 0.01f; // 전체 꼬리 개수에 따라 첫 꼬리 mass 작아지게

            for (int i = 0; i < tailCount; i++) // drag, mass 꼬리 늘어날수록 작아지게
            {
                tail[i].GetComponent<Rigidbody2D>().drag = drag_var[i];
                tail[i].GetComponent<Rigidbody2D>().angularDrag = drag_var[i];
                tail[i].GetComponent<Rigidbody2D>().mass = mass_var[i];
                if (mass_var[i] - 0.01f > 0)
                {
                    mass_var[i + 1] = mass_var[i] - 0.01f;
                }
                if (drag_var[i] - 0.15f > 0)
                {
                    drag_var[i + 1] = drag_var[i] - 0.15f;
                }
            }
        }

        if (tailCount <= 5)   //꼬리수 5개 이하시 카메라 크기 고정
        {
            if (tailCount_var2 <= 5)
            {
                camera.orthographicSize = 11;  // 카메라 사이즈 11
                tailCount_var2 = 5;
                cameraSize = 11;
            }
            else if (tailCount_var2 > 5)  // 꼬리수가 갑자기 확 줄었을 경우
            {
                if (timeDelay <= 1)
                {
                    timeElapsed += Time.deltaTime;
                    timeDelay = timeElapsed / 0.5f;
                    camera.orthographicSize = Mathf.Lerp(cameraSize, 11, timeDelay);
                }
                if (timeDelay > 1)
                {
                    cameraSize = camera.orthographicSize;
                    tailCount_var2 = tailCount;
                    timeDelay = 0;
                    timeElapsed = 0;
                }
            }
        }
        if (tailCount > 6) //꼬리수 10개 초과시 카메라 크기 증가
        {
            if (timeDelay <= 1)
            {
                timeElapsed += Time.deltaTime;
                timeDelay = timeElapsed / 0.5f;
                camera.orthographicSize = Mathf.Lerp(cameraSize, cameraSize + 1f * (tailCount - tailCount_var2), timeDelay);
            }
            if (timeDelay > 1)
            {
                cameraSize = camera.orthographicSize;
                tailCount_var2 = tailCount;
                timeDelay = 0;
                timeElapsed = 0;
            }
        }

        if (tailCost != tailCost_var)  // 코스트 관련 데미지 계산
        {
            tailCost_var = tailCost;
            if (tailCost / 5 < 1)
            {
                tailCostNum = 0;
            }
            else if (tailCost / 5 >= 1 && tailCost / 5 < 2)
            {
                tailCostNum = 1;
            }
            else if (tailCost / 5 >= 2 && tailCost / 5 < 3)
            {
                tailCostNum = 2;
            }
            else if (tailCost / 5 >= 3 && tailCost / 5 < 4)
            {
                tailCostNum = 3;
            }
            else if (tailCost / 5 >= 4 && tailCost / 5 < 5)
            {
                tailCostNum = 4;
            }
            else if (tailCost / 5 >= 5)   // tailcost 가 25이상일시
            {
                tailCostNum = 5;
            }
            if (tailCost < 5)
            {
                attackRange = attackRange_var;
            }
            else
            {
                attackRange = attackRange_var + 0.15f * (tailCost - 5);
            }
            while ((tailCost / 5 - k) >= 0)  //tailCost 5마다 tailCostDamage_var 1증가
            {
                k++;
                tailCostDamage_var++;
            }

            tailCostDamage = Mathf.Log(tailCost + 2, 5 * (tailCost / 5 + 1)) + tailCostDamage_var;

            k = 1;
            tailCostDamage_var = 0;
        }

        //if (isTailAOEHit == true) // 꼬리가 범위 공격 맞았을때   // 꼬리 광역기 맞아도 탈락X & 데미지 안입게
        //{
        //    for (int i = tailCount - 1; i >= 0; i--)
        //    {
        //        if (tail[i].gameObject.GetComponent<Tail_Tail>().isAOEHit == true)  // 범위 공격 맞은 꼬리만
        //        {
        //            if (AOEHitNum > tail[i].gameObject.GetComponent<Tail_Tail>().num) // 가장 낮은 꼬리의 번호를 가져와서
        //            {
        //                AOEHitNum = tail[i].gameObject.GetComponent<Tail_Tail>().num;
        //            }
        //            tail[i].gameObject.GetComponent<Tail_Tail>().isAOEHit = false;
        //        }
        //    }
        //    StartCoroutine(TailAOEHit(AOEHitNum));    
        //    AOEHitNum = 99;
        //    isTailAOEHit = false;
        //}

        if (headEnhance_point >= 6)   // 머리 강화시 추가 공격하는 플레이어 copy 2개 생성 , 공격속도는 고정
        {
            degree += Time.deltaTime * circleSpeed;
            if (isCopy == false)
            {
                isCopy = true;
                playerInstantiate1 = Instantiate(playerCopy, gameObject.transform.position, transform.rotation);
                playerInstantiate2 = Instantiate(playerCopy, gameObject.transform.position, transform.rotation);
            }
            else
            {
                playerInstantiate1.SetActive(true);
                //playerInstantiate1.transform.position=gameObject.transform.position + copyPos1;
                playerInstantiate1.GetComponent<Tail_PlayerCopy>().tailCostDamage = 0.4f * tailCostDamage;  // 본체의 0.4 데미지
                playerInstantiate1.GetComponent<Tail_PlayerCopy>().combo = combo;
                playerInstantiate1.GetComponent<Tail_PlayerCopy>().headEnhance_point = headEnhance_point;
                playerInstantiate1.GetComponent<Tail_PlayerCopy>().attackRange = attackRange;
                playerInstantiate1.GetComponent<Tail_PlayerCopy>().tailCostNum = tailCostNum;

                playerInstantiate2.SetActive(true);
                //playerInstantiate2.transform.position = gameObject.transform.position + copyPos2;
                playerInstantiate2.GetComponent<Tail_PlayerCopy>().tailCostDamage = 0.4f * tailCostDamage;
                playerInstantiate2.GetComponent<Tail_PlayerCopy>().combo = combo;
                playerInstantiate2.GetComponent<Tail_PlayerCopy>().headEnhance_point = headEnhance_point;
                playerInstantiate2.GetComponent<Tail_PlayerCopy>().attackRange = attackRange;
                playerInstantiate2.GetComponent<Tail_PlayerCopy>().tailCostNum = tailCostNum;
                if (degree < 360)
                {
                    var rad = Mathf.Deg2Rad * (degree);
                    var x1 = circleRadius * Mathf.Sin(rad);
                    var x2 = circleRadius * Mathf.Sin(rad + Mathf.PI);
                    var y1 = circleRadius * Mathf.Cos(rad);
                    var y2 = circleRadius * Mathf.Cos(rad + Mathf.PI);
                    playerInstantiate1.transform.position = transform.position + new Vector3(x1, y1);
                    playerInstantiate2.transform.position = transform.position + new Vector3(x2, y2);
                }
                else
                {
                    degree = 0;
                }

            }
        }
        else if (headEnhance_point < 6 && isCopy == true)
        {
            playerInstantiate1.SetActive(false);
            playerInstantiate2.SetActive(false);
        }


        //if (tailCount > tailDurationStartNum)  //꼬리수가 지속시간시작꼬리수를 넘어가면
        //{
        //    if (tailCount_Check != tailCount)
        //    {
        //        tailCount_Check = tailCount;
        //        int num = tailCount - tailDurationStartNum;
        //        for (int i = tailDurationList.Length - 1; i >= 0; i--)
        //        {
        //            if (num > 0)
        //            {
        //                timerTail = (int)tailDurationList.GetValue(i);
        //                num--;
        //            }
        //            else
        //            {
        //                break;
        //            }
        //        }
        //    }
        //    if (timerTail < 0)
        //    {
        //        tail[tailCount - 1].gameObject.GetComponent<Tail_Tail>().isDurationOver = true;     // 타이머 시간 다될시 꼬리 해제 신호
        //    }
        //    else
        //    {
        //        timerTail -= Time.deltaTime;
        //    }
        //}
        //else
        //{
        //    timerTail = 99;
        //}


        //if (Mathf.Abs(xSpeed) != 0) //     키 안누를시 속도 자동 감속  -> 없을시 계속이동
        //{
        //    if (xSpeed > 0)
        //    {
        //        xSpeed += -0.4f * acceleration * Time.deltaTime;
        //    }
        //    else if (xSpeed < 0)
        //    {
        //        xSpeed += 0.4f * acceleration * Time.deltaTime;
        //    }
        //}
        //if (Mathf.Abs(ySpeed) != 0)
        //{
        //    if (ySpeed > 0)
        //    {
        //        ySpeed += -0.4f * acceleration * Time.deltaTime;
        //    }
        //    else if (ySpeed < 0)
        //    {
        //        ySpeed += 0.4f * acceleration * Time.deltaTime;
        //    }
        //}

        //if(tailCount != tailCountVal)   // 꼬리수의 변화가 생기면 // 잘안되서 다르게 설정함
        //{
        //    tailCountVal = tailCount;
        //    EndPositionTailScaleGrow();
        //}

        ////////////////////////////
        /// 꼬리최대치일때 강화효과
        //////////////////////
        if (tailCount == tailMaxCount)  //현재꼬리와 꼬리갯수맥스
        {
            tailMaxFeverDamage = 3;
            gameObject.transform.GetChild(0).gameObject.SetActive(true); // 파티클 시스템 On         
        }
        else
        {
            tailMaxFeverDamage = 1;
            gameObject.transform.GetChild(0).gameObject.SetActive(false); // 파티클 시스템 Off           
        }
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Item_1"))  //꼬리강화아이템
        {
            if (isItemGet1 == true)         //효과 남아있는 상태면
            {
                StopCoroutine(Item1Get());
                StartCoroutine(Item1Get());
                collider.gameObject.SetActive(false);
            }
            else
            {
                StartCoroutine(Item1Get());
                collider.gameObject.SetActive(false);
            }
        }
        //if (collision.gameObject.CompareTag("Tail"))
        //{
        //    if (collision.gameObject.GetComponent<Tail_Tail>().isNew == true)
        //    {
        //        collision.gameObject.GetComponent<Tail_Tail>().isNew = false;
        //        playerTailGetCNT++;
        //    }
        //}

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isCrash = true;
            xSpeedVar = -1f * xSpeedVar;
            ySpeedVar = -1f * ySpeedVar;

        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            float posX;
            float posY;
            isCrash = true;
            xSpeed = -1f * xSpeed;
            ySpeed = -1f * ySpeed;
            EnemyDamage = collision.gameObject.GetComponent<Tail_DamageController>().EnemyAtkDmg;
            gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(EnemyDamage);
            if (!bMonsterCrash) // 충돌시 넉백되게끔
            {
                posX = this.transform.position.x - collision.transform.position.x;
                posY = this.transform.position.y - collision.transform.position.y;
                StartCoroutine(PlayerKnockBack(posX, posY));
            }

            /*StartCoroutine(Boom());*/   // 꼬리 한번에 다떨어지는거
        }
        if (collision.gameObject.CompareTag("EnemyBoss"))
        {
            float posX;
            float posY;
            isCrash = true;
            xSpeed = -1f * xSpeed;
            ySpeed = -1f * ySpeed;
            EnemyDamage = collision.gameObject.GetComponent<Tail_DamageController>().EnemyAtkDmg;
            gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(EnemyDamage);
            if (!bMonsterCrash) // 충돌시 넉백되게끔
            {
                posX = this.transform.position.x - collision.transform.position.x;
                posY = this.transform.position.y - collision.transform.position.y;
                StartCoroutine(PlayerBossKnockBack(posX, posY));
            }

            /*StartCoroutine(Boom());*/   // 꼬리 한번에 다떨어지는거
        }


    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Tail")) // 꼬리위에 있을때
        {
            if (tailCount == tailMaxCount)  //현재꼬리와 꼬리갯수맥스
            {
                //if (collision.gameObject.GetComponent<Tail_Tail>().isNew == true)
                //{
                //    collision.gameObject.GetComponent<Tail_Tail>().isNew = false;
                //    playerTailGetCNT++;
                //}
                if (collider.GetComponent<Tail_Tail>().isConnected == false)
                {
                    GetEnemyEvent(collider);
                    colliderEnemy = collider;
                }
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Tail"))
        {
            GetEnemyEventOff();
        }
    }

    void BulletAttackFireBall()
    {
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, attackRange);
        foreach (Collider2D collider in collider2D)
        {
            if (collider.tag == "Enemy" || collider.tag == "EnemyBoss")
            {
                if (headEnhance_point < 3)  // 일반 머리 공격
                {
                    if (currentTime <= 0)
                    {
                        x = gameObject.transform.position.x - collider.transform.position.x;
                        y = gameObject.transform.position.y - collider.transform.position.y;

                        //if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 회전계산
                        //{
                        //    angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                        //}
                        //else if (x < 0 && y > 0)
                        //{
                        //    angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                        //}
                        //else if (x > 0 && y < 0)
                        //{
                        //    angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                        //}
                        //else if (x > 0 && y > 0)
                        //{
                        //    angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                        //}
                        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);


                        GameObject bulletcopy = objectManager.MakeObject("playerBulletA");
                        bulletcopy.gameObject.transform.localPosition = gameObject.transform.position;
                        float bulletSpeed = bulletcopy.GetComponent<Tail_PlayerBullet>().bulletSpeed;

                        //머리공격 데미지계산식
                        bulletcopy.GetComponent<Tail_PlayerBullet>().bulletDamage = attackDamage
                            * (1 + 0.3f * (tailCostDamage));

                        Vector2 bulletVec = collider.transform.position - gameObject.transform.position;
                        //if (bulletVec.x <= 0.1f && bulletVec.y <= 0.1f)
                        //{
                        //    bulletVec = new Vector2(0.1f, 0.1f);
                        //}
                        float val = bulletSpeed / Mathf.Sqrt(bulletVec.x * bulletVec.x + bulletVec.y * bulletVec.y);
                        Rigidbody2D bulletRigid = bulletcopy.GetComponent<Rigidbody2D>();
                        bulletRigid.velocity = new Vector2(bulletVec.x * val, bulletVec.y * val);
                        //bulletcopy.transform.Rotate(0, 0, angle);
                        bulletcopy.transform.rotation = rotation;

                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임

                        headDamage_Accumulated += attackDamage * (1 + 0.3f * (tailCostDamage));
                        if (headDamage_Maximum < attackDamage * (1 + 0.3f * (tailCostDamage)))
                        {
                            headDamage_Maximum = attackDamage * (1 + 0.3f * (tailCostDamage));
                        }
                        tailGaugeCnt++;
                        GameManager.tailActiveGaugeCurrent += 5;

                        audioController.PlaySound("BULLET1");
                    }
                }
                //else  // 강화 머리 공격
                //{
                //    if (currentTime <= 0)
                //    {
                //        x = gameObject.transform.position.x - collider.transform.position.x;
                //        y = gameObject.transform.position.y - collider.transform.position.y;
                //        if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 레이저 회전계산
                //        {
                //            angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                //        }
                //        else if (x < 0 && y > 0)
                //        {
                //            angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                //        }
                //        else if (x > 0 && y < 0)
                //        {
                //            angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                //        }
                //        else if (x > 0 && y > 0)
                //        {
                //            angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                //        }


                //        Vector3 Pos = (gameObject.transform.position + collider.transform.position) / 2   // 레이저 위치 조절(적과 플레이어 사이)
                //            + 0.3f * (collider.transform.position - gameObject.transform.position);
                //        GameObject bulletcopy2 = Instantiate(bullet2, Pos, transform.rotation);
                //        float bulletSpeed2 = bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletSpeed;
                //        if (headEnhance_point >= 3 && headEnhance_point < 4)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }
                //        else if (headEnhance_point >= 4 && headEnhance_point < 5)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }
                //        else if (headEnhance_point >= 5)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }

                //        bulletcopy2.transform.Rotate(0, 0, angle);
                //        Vector3 bulletVec2 = collider.transform.position - gameObject.transform.position;

                //        Rigidbody2D bulletRigid2 = bulletcopy2.GetComponent<Rigidbody2D>();
                //        bulletRigid2.velocity = Mathf.Abs(bulletSpeed2) * bulletVec2 * 0.01f;
                //        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임
                //        tailGaugeCnt++;
                //        GameManager.tailActiveGaugeCurrent += 5;
                //    }
                //}
            }
            else if (collider.tag == "HitBox")
            {
                if (headEnhance_point < 3)  // 일반 머리 공격
                {
                    if (currentTime <= 0)
                    {
                        x = gameObject.transform.position.x - collider.transform.position.x;
                        y = gameObject.transform.position.y - collider.transform.position.y;

                        //if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 회전계산
                        //{
                        //    angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                        //}
                        //else if (x < 0 && y > 0)
                        //{
                        //    angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                        //}
                        //else if (x > 0 && y < 0)
                        //{
                        //    angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                        //}
                        //else if (x > 0 && y > 0)
                        //{
                        //    angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                        //}
                        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);


                        GameObject bulletcopy = objectManager.MakeObject("playerBulletA");
                        bulletcopy.gameObject.transform.localPosition = gameObject.transform.position;
                        float bulletSpeed = bulletcopy.GetComponent<Tail_PlayerBullet>().bulletSpeed;

                        bulletcopy.GetComponent<Tail_PlayerBullet>().bulletDamage = attackDamage   //머리공격 데미지계산식
                            * (1 + 0.3f * (tailCostDamage));

                        Vector2 bulletVec = collider.transform.position - gameObject.transform.position;
                        //if (bulletVec.x <= 0.1f && bulletVec.y <= 0.1f)
                        //{
                        //    bulletVec = new Vector2(0.1f, 0.1f);
                        //}
                        float val = bulletSpeed / Mathf.Sqrt(bulletVec.x * bulletVec.x + bulletVec.y * bulletVec.y);
                        Rigidbody2D bulletRigid = bulletcopy.GetComponent<Rigidbody2D>();
                        bulletRigid.velocity = new Vector2(bulletVec.x * val, bulletVec.y * val);

                        //bulletcopy.transform.Rotate(0, 0, angle);
                        bulletcopy.transform.rotation = rotation;

                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임

                        headDamage_Accumulated += attackDamage * (1 + 0.5f * (tailCostDamage));
                        if (headDamage_Maximum < attackDamage * (1 + 0.5f * (tailCostDamage)))
                        {
                            headDamage_Maximum = attackDamage * (1 + 0.5f * (tailCostDamage));
                        }
                        tailGaugeCnt++;
                        GameManager.tailActiveGaugeCurrent += 5;

                        audioController.PlaySound("BULLET1");
                    }
                }
            }
        }
    }

    void BulletAttackWindBall()
    {
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, attackRange);
        foreach (Collider2D collider in collider2D)
        {
            if (collider.tag == "Enemy" || collider.tag == "EnemyBoss")
            {
                if (headEnhance_point < 3)  // 일반 머리 공격
                {
                    if (currentTime <= 0)
                    {
                        x = gameObject.transform.position.x - collider.transform.position.x;
                        y = gameObject.transform.position.y - collider.transform.position.y;

                        //if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 회전계산
                        //{
                        //    angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                        //}
                        //else if (x < 0 && y > 0)
                        //{
                        //    angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                        //}
                        //else if (x > 0 && y < 0)
                        //{
                        //    angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                        //}
                        //else if (x > 0 && y > 0)
                        //{
                        //    angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                        //}
                        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);


                        GameObject bulletcopy = objectManager.MakeObject("playerBulletB");
                        bulletcopy.gameObject.transform.localPosition = gameObject.transform.position;
                        float bulletSpeed = bulletcopy.GetComponent<Tail_PlayerBullet>().bulletSpeed;

                        //머리공격 데미지계산식
                        bulletcopy.GetComponent<Tail_PlayerBullet>().bulletDamage = attackDamage
                            * (1 + 0.3f * (tailCostDamage));

                        Vector2 bulletVec = collider.transform.position - gameObject.transform.position;
                        //if (bulletVec.x <= 0.1f && bulletVec.y <= 0.1f)
                        //{
                        //    bulletVec = new Vector2(0.1f, 0.1f);
                        //}
                        float val = bulletSpeed / Mathf.Sqrt(bulletVec.x * bulletVec.x + bulletVec.y * bulletVec.y);
                        Rigidbody2D bulletRigid = bulletcopy.GetComponent<Rigidbody2D>();
                        bulletRigid.velocity = new Vector2(bulletVec.x * val, bulletVec.y * val);
                        //bulletcopy.transform.Rotate(0, 0, angle);
                        bulletcopy.transform.rotation = rotation;

                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임

                        headDamage_Accumulated += attackDamage * (1 + 0.3f * (tailCostDamage));
                        if (headDamage_Maximum < attackDamage * (1 + 0.3f * (tailCostDamage)))
                        {
                            headDamage_Maximum = attackDamage * (1 + 0.3f * (tailCostDamage));
                        }
                        tailGaugeCnt++;
                        GameManager.tailActiveGaugeCurrent += 5;

                        audioController.PlaySound("BULLET1");
                    }
                }
                //else  // 강화 머리 공격
                //{
                //    if (currentTime <= 0)
                //    {
                //        x = gameObject.transform.position.x - collider.transform.position.x;
                //        y = gameObject.transform.position.y - collider.transform.position.y;
                //        if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 레이저 회전계산
                //        {
                //            angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                //        }
                //        else if (x < 0 && y > 0)
                //        {
                //            angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                //        }
                //        else if (x > 0 && y < 0)
                //        {
                //            angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                //        }
                //        else if (x > 0 && y > 0)
                //        {
                //            angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                //        }


                //        Vector3 Pos = (gameObject.transform.position + collider.transform.position) / 2   // 레이저 위치 조절(적과 플레이어 사이)
                //            + 0.3f * (collider.transform.position - gameObject.transform.position);
                //        GameObject bulletcopy2 = Instantiate(bullet2, Pos, transform.rotation);
                //        float bulletSpeed2 = bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletSpeed;
                //        if (headEnhance_point >= 3 && headEnhance_point < 4)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }
                //        else if (headEnhance_point >= 4 && headEnhance_point < 5)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.2f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }
                //        else if (headEnhance_point >= 5)
                //        {
                //            bulletcopy2.GetComponent<Tail_PlayerBullet2>().bulletDamage = 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo)
                //            * (1 + 0.3f * tailCostDamage);
                //            headDamage_Accumulated += 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            if (headDamage_Maximum < 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage))
                //            {
                //                headDamage_Maximum = 1.4f * 1.5f * attackDamage * (1 + 0.05f * combo) * (1 + 0.3f * tailCostDamage);
                //            }
                //        }

                //        bulletcopy2.transform.Rotate(0, 0, angle);
                //        Vector3 bulletVec2 = collider.transform.position - gameObject.transform.position;

                //        Rigidbody2D bulletRigid2 = bulletcopy2.GetComponent<Rigidbody2D>();
                //        bulletRigid2.velocity = Mathf.Abs(bulletSpeed2) * bulletVec2 * 0.01f;
                //        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임
                //        tailGaugeCnt++;
                //        GameManager.tailActiveGaugeCurrent += 5;
                //    }
                //}
            }
            else if (collider.tag == "HitBox")
            {
                if (headEnhance_point < 3)  // 일반 머리 공격
                {
                    if (currentTime <= 0)
                    {
                        x = gameObject.transform.position.x - collider.transform.position.x;
                        y = gameObject.transform.position.y - collider.transform.position.y;

                        //if (x < 0 && y < 0)  // 강화 머리공격 적위치에 따른 회전계산
                        //{
                        //    angle = Mathf.Rad2Deg * Mathf.Atan2(-y, -x);
                        //}
                        //else if (x < 0 && y > 0)
                        //{
                        //    angle = -Mathf.Rad2Deg * Mathf.Atan2(y, -x);
                        //}
                        //else if (x > 0 && y < 0)
                        //{
                        //    angle = 90 + Mathf.Rad2Deg * Mathf.Atan2(x, -y);
                        //}
                        //else if (x > 0 && y > 0)
                        //{
                        //    angle = -90 - Mathf.Rad2Deg * Mathf.Atan2(x, y);
                        //}
                        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
                        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);


                        GameObject bulletcopy = objectManager.MakeObject("playerBulletB");
                        bulletcopy.gameObject.transform.localPosition = gameObject.transform.position;
                        float bulletSpeed = bulletcopy.GetComponent<Tail_PlayerBullet>().bulletSpeed;

                        bulletcopy.GetComponent<Tail_PlayerBullet>().bulletDamage = attackDamage   //머리공격 데미지계산식
                            * (1 + 0.3f * (tailCostDamage));

                        Vector2 bulletVec = collider.transform.position - gameObject.transform.position;
                        //if (bulletVec.x <= 0.1f && bulletVec.y <= 0.1f)
                        //{
                        //    bulletVec = new Vector2(0.1f, 0.1f);
                        //}
                        float val = bulletSpeed / Mathf.Sqrt(bulletVec.x * bulletVec.x + bulletVec.y * bulletVec.y);
                        Rigidbody2D bulletRigid = bulletcopy.GetComponent<Rigidbody2D>();
                        bulletRigid.velocity = new Vector2(bulletVec.x * val, bulletVec.y * val);

                        //bulletcopy.transform.Rotate(0, 0, angle);
                        bulletcopy.transform.rotation = rotation;

                        currentTime = coolTime / (1f + 0.2f * (tailCostNum));  // 머리공격 쿨타임

                        headDamage_Accumulated += attackDamage * (1 + 0.5f * (tailCostDamage));
                        if (headDamage_Maximum < attackDamage * (1 + 0.5f * (tailCostDamage)))
                        {
                            headDamage_Maximum = attackDamage * (1 + 0.5f * (tailCostDamage));
                        }
                        tailGaugeCnt++;
                        GameManager.tailActiveGaugeCurrent += 5;

                        audioController.PlaySound("BULLET1");
                    }
                }
            }
        }
    }

    public void OnKeyBoard()  // 키 입력시 플레이어 움직임 제어 , 키 안누를시 호출 X,  키입력 제어는 다 여기 통해서 해야됨
    {
        if (Input.GetKeyDown(KeyCode.Escape))       // esc 누를시 일시정지
        {
            if (sceneControl.PausePanel.activeSelf == true)
            {
                sceneControl.PausePanel.SetActive(false);
                Time.timeScale = 1;
            }
            else
            {
                sceneControl.PausePanel.SetActive(true);
                Time.timeScale = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))       // Q 누를시 게이지 채워진 상태면 꼬리공격활성화
        {
            if (GameManager.tailActiveGaugeMiniActive >= 1)   // 게이지 스택이 1이상이면
            {
                if (isEnchanted == false || (isEnchanted == true && isTailSecondAttack == true))    // 두번 누르는거 방지, 강화안되어있거나, 꼬리차지공격활성화중이면
                {
                    isEnchanted = true;
                    isTailSecondAttack = false;
                    if (GameManager.tailActiveGaugeMiniActive == 2)
                    {
                        GameManager.TailActiveGaugePanelSmall2.SetActive(false);
                    }
                    else if (GameManager.tailActiveGaugeMiniActive == 1)
                    {
                        GameManager.TailActiveGaugePanelSmall1.SetActive(false);
                        GameManager.TailActiveGaugePanelSmall2.SetActive(false);
                    }
                    GameManager.tailActiveGaugeMiniActive--;
                    isEnchanted_var = 1;
                    tailAttackCA = 0;
                    for (int i = 0; i < tailCount; i++)
                    {
                        tail[i].gameObject.layer = 26;
                        tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
                    }
                }
            }
            else
            {
                return;
            }
        }
        if (Input.GetKeyDown(KeyCode.Z))       // Z 누를시 꼬리획득
        {
            GameManager.GetEnemyButton();
        }



        //20230904  PC Test용으로 살려달라해서...  가속도 사양 모바일이랑 다름
        //if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0 && !isCrash)
        //{
        //    if (Input.GetKey(KeyCode.LeftShift) && (CurrentDashPoint > 1) /*&& Tail_GameManager.isDashUnlock*/)
        //    {
        //        if (dashRushTime > 0)
        //        {
        //            dashRushTime -= Time.deltaTime;


        //            xSpeed = 1.5f * xSpeedVar;
        //            ySpeed = 1.5f * ySpeedVar;

        //            CurrentDashPoint -= 33.3f * Time.deltaTime;       // 50 기준 1.5초 정도사용시 다 쓰게 끔 33.3
        //            this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);

        //            dashSpeed_PC = 1.5f + dashRushTime * 5;
        //            moveVector.x = xSpeed;
        //            moveVector.y = ySpeed;
        //        }

        //        else
        //        {
        //            xSpeed = 1.5f * xSpeedVar;
        //            ySpeed = 1.5f * ySpeedVar;

        //            CurrentDashPoint -= 33.3f * Time.deltaTime;       // 50 기준 1.5초 정도사용시 다 쓰게 끔 33.3
        //            this.PlayerDashBar.GetComponent<ImgsFillDynamic>().SetValue(CurrentDashPoint / PlayerDashPoint, true, 2f);

        //            dashSpeed_PC = 1.5f;
        //            moveVector.x = xSpeed;
        //            moveVector.y = ySpeed;
        //        }

        //    }
        //    else
        //    {
        //        if (dashRushTimeCoolTime > 0)
        //        {
        //            dashRushTimeCoolTime -= Time.deltaTime;
        //        }
        //        else
        //        {
        //            dashRushTimeCoolTime = 0.2f;
        //            dashRushTime = dashRushTimeVal;
        //        }

        //        xSpeed = xSpeedVar;
        //        ySpeed = ySpeedVar;

        //        dashSpeed_PC = 1.0f;
        //        moveVector.x = xSpeed;
        //        moveVector.y = ySpeed;
        //    }
        //}

        //if (Input.GetAxisRaw("Horizontal") > 0)
        //{
        //    if (Input.GetAxisRaw("Vertical") > 0)
        //    {
        //        xSpeedVar = 0.75f;
        //        ySpeedVar = 0.75f;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") == 0)
        //    {
        //        xSpeedVar = 1;
        //        ySpeedVar = 0;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") < 0)
        //    {
        //        xSpeedVar = 0.75f;
        //        ySpeedVar = -0.75f;
        //    }
        //}
        //else if (Input.GetAxisRaw("Horizontal") == 0)
        //{
        //    if (Input.GetAxisRaw("Vertical") > 0)
        //    {
        //        xSpeedVar = 0;
        //        ySpeedVar = 1;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") == 0)
        //    {
        //        xSpeedVar = 0;
        //        ySpeedVar = 0;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") < 0)
        //    {
        //        xSpeedVar = 0;
        //        ySpeedVar = -1;
        //    }
        //}
        //else if (Input.GetAxisRaw("Horizontal") < 0)
        //{
        //    if (Input.GetAxisRaw("Vertical") > 0)
        //    {
        //        xSpeedVar = -0.75f;
        //        ySpeedVar = 0.75f;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") == 0)
        //    {
        //        xSpeedVar = -1;
        //        ySpeedVar = 0;
        //    }
        //    else if (Input.GetAxisRaw("Vertical") < 0)
        //    {
        //        xSpeedVar = -0.75f;
        //        ySpeedVar = -0.75f;
        //    }
        //}
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(gameObject.transform.position, attackRange);

    }

    void DisEnchantItem()
    {
        isEnchanted = false;
        for (int i = 0; i < tailCount; i++)
        {
            tail[i].gameObject.layer = 24;
            tail[i].GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        }
    }

    void PlayerDie()
    {
        isPlayerDie = true;
        animator.SetBool("isDead", true);
        rigid.constraints = RigidbodyConstraints2D.FreezePosition;
        sprite.color = new Color(1, 0, 0.5f, 0.5f);
        sprite.flipY = true;
        collider.enabled = false;
        GameObject.FindWithTag("GameOverPanel").transform.GetChild(0).gameObject.SetActive(true);
        attackRange = 0;
    }


    IEnumerator Boom() //꼬리 한번에 다떨어지는거          // 20230904 Boom 잠시 비활성화
    {

        //for (int i = tailCount - 1; i >= 0; i--)
        //{
        //    float X = Random.Range(-60, 61);      // 꼬리 탈락시 퍼지는 속도벡터(조정가능)
        //    float Y = Random.Range(-60, 61);
        //    if (tailEnhance_var == 1)
        //    {
        //        tail[i].gameObject.GetComponent<Tail_Tail>().transform.localScale = tail[i].gameObject.GetComponent<Tail_Tail>().realScale;
        //        tailEnhance_var = 0;
        //    }
        //    tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.connectedBody = null;
        //    tail[i].gameObject.GetComponent<Tail_Tail>().head = null;
        //    tail[i].gameObject.layer = 24;          
        //    tailCost -= tail[i].GetComponent<Tail_TailData>().tailCost;
        //    headEnhance_point -= tail[i].gameObject.GetComponent<Tail_TailData>().headEnhance_var;
        //    tailEnhance_point -= tail[i].gameObject.GetComponent<Tail_TailData>().tailEnhance_var;
        //    speedEnhance_pointA -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_A;
        //    speedEnhance_pointB -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_B;
        //    speedEnhance_pointC -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_C;
        //    tail[i].gameObject.GetComponent<Tail_Tail>().isConnected = false;
        //    tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.enabled = false;
        //    tail[i].gameObject.GetComponent<Tail_Tail>().num = 90;
        //    tail[i].gameObject.GetComponent<Tail_Tail>().rigid.velocity = new Vector2(rigid.velocity.x + X, rigid.velocity.y + Y) * -1 / (3 + 10 * (Time.deltaTime) * (Time.deltaTime));

        //    tail[i] = null;
        //}
        //tailCount = 0;
        //yield return new WaitForSeconds(0.00f);

        gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(10);  // 꼬리 적과 충돌시 플레이어 10데미지 (실험중)
        yield break;
    }

    public IEnumerator TailAOEHit(int AOEHitNum)
    {
        for (int i = tailCount - 1; i >= AOEHitNum; i--)
        {
            float X = Random.Range(-60, 61);      // 꼬리 탈락시 퍼지는 속도벡터(조정가능)
            float Y = Random.Range(-60, 61);
            if (tailEnhance_var == 1)
            {
                tail[i].gameObject.GetComponent<Tail_Tail>().transform.localScale = tail[i].gameObject.GetComponent<Tail_Tail>().realScale;
                tailEnhance_var = 0;
            }
            tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.connectedBody = null;
            tail[i].gameObject.GetComponent<Tail_Tail>().head = null;
            tail[i].gameObject.layer = 24;
            tailCost -= tail[i].GetComponent<Tail_TailData>().tailCost;
            tailCount--;
            headEnhance_point -= tail[i].gameObject.GetComponent<Tail_TailData>().headEnhance_var;
            tailEnhance_point -= tail[i].gameObject.GetComponent<Tail_TailData>().tailEnhance_var;
            speedEnhance_pointA -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_A;
            speedEnhance_pointB -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_B;
            speedEnhance_pointC -= tail[i].gameObject.GetComponent<Tail_TailData>().speedEnhance_C;

            tail[i].gameObject.GetComponent<Tail_Tail>().isConnected = false;
            tail[i].gameObject.GetComponent<Tail_Tail>().springJoint.enabled = false;
            tail[i].gameObject.GetComponent<Tail_Tail>().num = 1000;
            tail[i].gameObject.GetComponent<Tail_Tail>().rigid.velocity = new Vector2(rigid.velocity.x + X, rigid.velocity.y + Y) * -1 / (3 + 10 * (Time.deltaTime) * (Time.deltaTime));

            tail[i] = null;
        }
        gameObject.GetComponent<Tail_DamageController>().PlayerOnDamage(3);  // 꼬리 적과 충돌시 플레이서 3데미지 (실험중)

        yield return new WaitForSeconds(0);
        yield break;
    }
    public IEnumerator Item1Get()   // 임시임 없어질 예정
    {
        isItemGet1 = true; // 중복실행방지
        if (isSpeedEnhance == false) //슈퍼소닉 꺼져있으면
        {
            gameObject.transform.GetChild(0).gameObject.SetActive(true); // 파티클 시스템 On
        }
        else
        {

        }
        runSpeed = runSpeed * 1.3f;
        yield return new WaitForSeconds(4);
        if (isSpeedEnhance == true)
        {

        }
        else
        {
            gameObject.transform.GetChild(0).gameObject.SetActive(false); // 파티클 시스템 off
        }
        isItemGet1 = false;
        runSpeed = runSpeed / 1.3f;
        yield break;
    }



    ////////////////////////////////////////////////////////////////////////// 
    ///Mobile
    //////////////////////////////////////////////////////////////////////////
    //mobile
    public void ButtonDown(string type) // 버튼 눌렸을때
    {
        switch (type)
        {
            case "DASH":
                isDashActive = true;
                break;
        }
    }
    public void ButtonUp(string type)
    {
        switch (type)
        {
            case "DASH":
                isDashActive = false;
                break;

        }
    }
    public void ButtonClick(string type)
    {
        switch (type)
        {
            case "TAILACTIVE":
                isTailActiveClick = true;
                break;
        }
    }

    public void PauseButtonClick()         // UI에서 Pause button 누를시
    {

        if (sceneControl.PausePanel.activeSelf == true)
        {
            sceneControl.PausePanel.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            sceneControl.PausePanel.SetActive(true);
            Time.timeScale = 0;
        }

    }

    public void GetEnemyEvent(Collider2D collider)  //적 꼬리 충돌시
    {
        GameManager.isGetEnemy = true;
        GameManager.GetEnemyTail(collider);
    }

    public void GetEnemyEventOff()  //적 꼬리 충돌 범위 해제시
    {
        GameManager.isGetEnemy = false;
        GameManager.GetEnemyTailOff();
    }

    public Collider2D GetEnemyTailOut(out Collider2D colldier)  // 게임매니저에 꼬리 정보 반환해주는 용도
    {
        colldier = colliderEnemy;
        return colldier;
    }
    public void EndPositionTailScaleGrow() // 끝자리의 꼬리 크기 크게
    {
        if (tailCount >= 2)
        {
            for (int index = 0; index < tailCount; index++)
            {
                tail[index - 1].gameObject.GetComponent<Tail_Tail>().isEndTail = false;
            }
            tail[tailCount - 1].gameObject.GetComponent<Tail_Tail>().isEndTail = true;
        }
        else if (tailCount == 1)
        {
            tail[tailCount - 1].gameObject.GetComponent<Tail_Tail>().isEndTail = true;
        }
    }
    //몬스터 충돌시 플레이어 밀림
    IEnumerator PlayerKnockBack(float x, float y)
    {
        bMonsterCrash = true;

        float knockBackTime = 0;

        while (knockBackTime <= 0.2f)
        {
            transform.Translate(Vector2.right * (Time.deltaTime) * 10f * x);
            transform.Translate(Vector2.up * (Time.deltaTime) * 10f * y);
            knockBackTime += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(0.2f);
        bMonsterCrash = false;
        yield break;
    }
    //몬스터 충돌시 플레이어 밀림
    IEnumerator PlayerBossKnockBack(float x, float y)
    {
        bMonsterCrash = true;

        float knockBackTime = 0;

        while (knockBackTime <= 0.2f)
        {
            transform.Translate(Vector2.right * (Time.deltaTime) * 3f * x);
            transform.Translate(Vector2.up * (Time.deltaTime) * 4f * y);
            knockBackTime += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(0.2f);
        bMonsterCrash = false;
        yield break;
    }
}
