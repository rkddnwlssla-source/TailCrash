using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Slider = UnityEngine.UI.Slider;
using UnityEngine.UI;
using TMPro;

public class Tail_EnemyBossSlime : Tail_EnemyController
{
    Animator animator;
    CapsuleCollider2D CapsuleColliderMain;
    CapsuleCollider2D CapsuleColliderHitBox;
    GameObject skillHud;
    GameObject damageHud1;
    GameObject damageHud2;
    GameObject monsterSpawner;
    GameObject BossHpSliderPanel;
    GameObject BossDownGaugeSliderPanel;
    Slider BossHpSlider;
    Slider BossDownGaugeSlider;
    int dir_x, dir_y;
    float speed_x, speed_y;
    float time;
    public float traceRange;  // 추적범위 (원반지름)
    float var;
    int bossMainState; // 보스 스테이터스 상태값
    float bossTimer1;
    int bossPatternNum; // 패턴 선택 번호
    int bossPatternNumMax; // 패턴 선택 번호
    bool isSmallState; // 보스가 슬라임 형태인지
    int ComboHit;   // 보스 연속공격
    bool isCoroutine; // 코루틴 내부입력중인지
    bool isBossFatal; // 보스 광폭화
    float enemyChangeHp; // 적 변신 Hp
    float enemyChange2Hp; // 적 변신 Hp
    bool HPChange;
    bool HPChangeOnce;
    bool enemyHPChange;
    bool enemyHPChange2;
    bool downGaugeChange;
    bool bossSkillMoving;
    float bossSkillMovingSpeed;
    float bossMotionSpeed;
    float bossFatalMotionSpeed;
    bool isTransformComplete; //변신했는지
    bool isEnemyDown; //다운 상태인지 
    Vector3 PlayerPosition;


    // 오브젝트 매니저 사용
    //[HideInInspector] public Tail_ObjectManager objectManager;
    [HideInInspector] public Tail_Player player;
    [HideInInspector] Tail_UIManager tail_UIManager;

    enum BossState
    {
        Small = -2,
        Transform,
        STOP = 0,
        TRACE,
        PATTERNCHOOSE,
        ATTACK1,
        ATTACK2,
        ATTACK3,
        ATTACK4,
        ATTACK5,
        Down,
        DEAD

    }

    enum GameObjects
    {
        Panel1, Panel2, Panel3, GameClearPanel, Panel5, Panel6, comboPanel, TailSelectPanel,
        TailSlotPanel1, TailSlotPanel2, TailSlotPanel3, GameClearAchivePanel, PausePanel,
        TailActiveGaugePanelSmall1, TailActiveGaugePanelSmall2, ClearBlackPanel, LoadingPanel,
        GetEnemyTailPanel, EnemyBagPanel, BossHpSliderPanel, BossDownGaugeSliderPanel
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        collider = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        CapsuleColliderMain = GetComponent<CapsuleCollider2D>();
        CapsuleColliderHitBox = this.transform.Find("HitBox").GetComponent<CapsuleCollider2D>();
        damageHud1 = this.transform.Find("DamageHud1").gameObject;
        damageHud2 = this.transform.Find("DamageHud2").gameObject;
        skillHud = this.transform.Find("SkillHud").gameObject;
        //BossHpSliderPanel = GameObject.FindGameObjectWithTag("BossHPSliderPanel");
        //BossHpSlider = GameObject.FindGameObjectWithTag("BossHPSlider").GetComponent<Slider>();
        //hud.transform.position = new Vector2(0, -0.3f);
        monsterSpawner = this.transform.Find("BossSkillMonsterSpawner").gameObject;
        this.tag = "Untagged";
        EnemyCurrentHp = EnemyHP;
        hp = EnemyCurrentHp;
        EnemyCurrentDownGauge = EnemyDownGaugeMax;
        downGauge = EnemyCurrentDownGauge;
        enemyHpSlider.gameObject.SetActive(false);
        EnemyAtkDmg = EnemyAtk;
        var = 0;
        bossMainState = (int)BossState.Small;
        bossTimer1 = 3.0f;
        isSmallState = true;
        ComboHit = 3;
        isCoroutine = false;
    }

    private void Start()
    {
        tail_UIManager = Tail_UIManager.GetInstance_UIManager();
        BossHpSliderPanel = tail_UIManager.Get<GameObject>((int)GameObjects.BossHpSliderPanel);
        BossDownGaugeSliderPanel = tail_UIManager.Get<GameObject>((int)GameObjects.BossDownGaugeSliderPanel);

        enemyChangeHp = EnemyHP * 0.9f;
        enemyChange2Hp = EnemyHP * 0.3f;
        BossHpSlider = BossHpSliderPanel.transform.GetChild(0).GetComponent<Slider>();
        BossDownGaugeSlider = BossDownGaugeSliderPanel.transform.GetChild(0).GetComponent<Slider>();
        BossHpSliderPanel.SetActive(false);
        BossDownGaugeSliderPanel.SetActive(false);
        ObjectManager = Tail_ObjectManager.GetInstance_ObjectManager();
        player = Tail_Player.GetInstance_Player();
        hudPos.position = this.damageHud1.transform.position;
        skillHudPos.position = this.skillHud.transform.position;
        bossMotionSpeed = 1;
        bossFatalMotionSpeed = 1.5f;
        if (EnemyDownGaugeMax == 0)
        {
            EnemyDownGaugeMax = EnemyHP / 3;
        }

    }
    // Update is called once per frame
    void Update()
    {
        //보스 전체 루틴
        switch (bossMainState)
        {
            case (int)BossState.Small:
                StartCoroutine(SmallState());
                break;
            case (int)BossState.Transform:
                if (!isCoroutine)
                    StartCoroutine(Transform());
                break;
            case (int)BossState.STOP:
                bossMainState = (int)BossState.TRACE;
                break;
            case (int)BossState.TRACE:
                StartCoroutine(Trace());
                break;
            case (int)BossState.PATTERNCHOOSE:
                if (!isCoroutine)
                    StartCoroutine(PatternChoose());
                break;
            case (int)BossState.ATTACK1:        //  보스 1회 공격
                if (!isCoroutine)
                    StartCoroutine(BossSlimeAttack1());
                break;
            case (int)BossState.ATTACK2:        // 보스 3회 공격
                if (!isCoroutine)
                    StartCoroutine(BossSlimeAttack2());
                break;
            case (int)BossState.ATTACK3:        // 보스 스매쉬
                if (!isCoroutine)
                    StartCoroutine(BossSlimeAttack3());
                break;
            case (int)BossState.ATTACK4:
                if (!isCoroutine)
                    StartCoroutine(BossSlimeAttack4());
                break;
            case (int)BossState.ATTACK5:
                if (!isCoroutine)
                    StartCoroutine(BossSlimeAttack5());
                break;
            case (int)BossState.Down:
                if (!isCoroutine)
                    StartCoroutine(BossDown());
                break;
            case (int)BossState.DEAD:
                break;

        }

        // 보스 패턴 쿨타임 
        if (bossTimer1 >= 0)
        {
            bossTimer1 -= Time.deltaTime;
        }
        else
        {

            if (!isBossFatal)
            {
                bossTimer1 = 5.0f;
                //bossPatternNum = Random.Range(1, 101);
                bossPatternNum = Random.Range(1, bossPatternNumMax);
            }
            else
            {
                bossTimer1 = 2.5f;
                bossPatternNum = Random.Range(1, bossPatternNumMax);
            }

        }


        if (EnemyCurrentHp < enemyChangeHp)    // 체력 90퍼이하로 감소시 변신
        {
            isSmallState = false;
            enemyHPChange = true;
        }

        if (EnemyCurrentHp < enemyChange2Hp)    // 체력 30퍼이하로 감소시 광폭화
        {
            isSmallState = false;
            enemyHPChange2 = true;
            isBossFatal = true;
            bossMotionSpeed = bossFatalMotionSpeed;
        }
        if (enemyHPChange)
        {
            StartCoroutine(BossHPValue());
        }
        if(downGauge != EnemyCurrentDownGauge && isTransformComplete)
        {
            if (downGauge > 0)
            {
                EnemyCurrentDownGauge = downGauge;
                StartCoroutine(BossDownGaugeValue());
            }
            else
            {
                EnemyCurrentDownGauge = 0;
                isEnemyDown = true;
                StartCoroutine(BossDownGaugeValue());
            }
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

            if (!isKnockBack)
            {
                StartCoroutine(KnockBack(posX, posY));  // 넉백
            }

            if (EnemyCurrentHp <= 0 && isDead == false)
            {
                isDead = true;
                Tail_GameManager.MonsterDeadCNT++;
                if (this.GetComponent<Tail_EnemyData>().EnemyCost == 3)
                {
                    Tail_GameManager.EliteMonsterDeadCNT++;
                }
                if (this.GetComponent<Tail_EnemyData>().isBoss == true)
                {
                    Tail_GameManager.isBossDead = true;
                }
                var = 1;


                //sprite.color = new Color(1, 0, 0.5f, 0.5f);

                collider.enabled = false;
                animator.speed = 1;
                animator.SetTrigger("isDemonDead");
                //StartCoroutine(TailDrop(0));  //30퍼센트확률로 꼬리드롭 0~100 변경가능
                Invoke("DeActive", 3);
                Invoke("UnActiveHpSlider", 1);
                StopMove();

            }
            else
            {
                Invoke("UnActiveHpSlider", 5);
                sprite.color = new Color(1, 0.9f, 0.02f, 0.5f);
                Invoke("ReturnEnemyColor", 1);
            }
        }


        // 보스  스킬 사용시 플레이어 쪽으로 순간적으로 돌진
        if (bossSkillMoving)
        {
            if (gameObject.transform.position.x - PlayerPosition.x > 0)
            {
                sprite.flipX = false;
            }
            else
            {
                sprite.flipX = true;
            }
            float step = bossSkillMovingSpeed * Time.deltaTime;
            gameObject.transform.position = Vector3.Lerp(gameObject.transform.position, PlayerPosition, step);
        }

        if (ObjectManager.AwakeEnemyCntNum <= 5)     // 몹수 꼬리수에 따라 일반몹젠률 조정
        {
            if (player.tailCount <= 5)
            {
                bossPatternNumMax = 105;
            }
            else if (player.tailCount <= 3)
            {
                bossPatternNumMax = 115;
            }
            else if (player.tailCount <= 1)
            {
                bossPatternNumMax = 125;
            }
            else
            {
                bossPatternNumMax = 100;
            }
        }
        else
        {
            bossPatternNumMax = 100;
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
        //if (!isKnockBack)
        //{
        //    rigid.velocity = new Vector2(speed_x, speed_y);
        //    if (time > 2 && isTrace == false)
        //    {
        //        RandomVelocity();

        //        time = 0;
        //    }
        //    else if (time <= 2)
        //    {
        //        time += Time.deltaTime;
        //    }

        //    if ((rigid.velocity.x * rigid.velocity.x + rigid.velocity.y * rigid.velocity.y) > 0)
        //    {
        //        animator.SetBool("isTrace", true);
        //    }
        //    else
        //    {
        //        animator.SetBool("isTrace", false);
        //    }
        //}
    }

    void RandomVelocity()
    {
        dir_x = Random.Range(-1, 2);
        dir_y = Random.Range(-1, 2);
        speed_x = dir_x * speed;
        speed_y = dir_y * speed;
        rigid.velocity = new Vector2(speed_x, speed_y);
    }
    IEnumerator SmallState()
    {
        if (isSmallState)
        {
            StartCoroutine(SlimeTrace());
        }
        else
        {
            bossMainState = (int)BossState.Transform;
            yield break;
        }
        yield break;
    }
    IEnumerator Transform()   // 변신시 collider 사이즈 조절까지함
    {
        isCoroutine = true;
        knockBackPower = 0;
        speed = 4.5f;
        hudPos.position = this.damageHud2.transform.position;
        downGauge = EnemyDownGaugeMax;
        EnemyCurrentDownGauge = downGauge;
        //hud.transform.position = new Vector2(0, 0.3f);
        transform.position = gameObject.transform.position;
        CapsuleColliderHitBox.enabled = false;
        BossHpSliderPanel.SetActive(true);
        BossDownGaugeSliderPanel.SetActive(true);
        BossHpSlider.maxValue = enemyChangeHp;
        BossHpSlider.value = 1;
        BossHpSlider.value = Mathf.Lerp(BossHpSlider.value, BossHpSlider.maxValue, Time.deltaTime * 10); //선형보간 함수로 체력이 부드럽게 깎임
        BossDownGaugeSlider.maxValue = EnemyDownGaugeMax;
        BossDownGaugeSlider.value = 1;
        BossDownGaugeSlider.value = BossDownGaugeSlider.maxValue; //선형보간 함수로 체력이 부드럽게 깎임
        //BossDownGaugeSlider.value = Mathf.Lerp(BossDownGaugeSlider.value, BossDownGaugeSlider.maxValue, Time.deltaTime * 10); //선형보간 함수로 체력이 부드럽게 깎임
        this.tag = "EnemyBoss";
        CapsuleColliderMain.enabled = true;
        CapsuleColliderMain = GetComponent<CapsuleCollider2D>();
        CapsuleColliderMain.offset = new Vector2(0.05f, -0.4f);
        CapsuleColliderMain.size = new Vector2(0.6f, 0.7f);

        animator.SetTrigger("SmallDead");
        yield return new WaitForSeconds(2.5f);
        isTransformComplete = true;
        bossMainState = (int)BossState.STOP;
        animator.SetBool("isDemon", true);
        isCoroutine = false;
        

        yield break;
    }

    IEnumerator SlimeTrace()
    {
        animator.SetBool("isDemonTrace", true);
        Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, traceRange);
        foreach (Collider2D collider in collider2D)
        {
            if (collider.CompareTag("Player") && var == 0)
            {
                if (collider.transform.position.x - transform.position.x < 0)
                {
                    sprite.flipX = false;
                }
                else
                {
                    sprite.flipX = true;
                }
                Vector3 movePos = new Vector3(collider.transform.position.x, collider.transform.position.y + 6);
                transform.position = Vector3.MoveTowards(transform.position, movePos, Time.deltaTime * speed);
            }
        }
        yield break;
    }


    IEnumerator Trace()
    {
        if (bossTimer1 > 0.05f)
        {
            animator.SetBool("isDemonTrace", true);
            Collider2D[] collider2D = Physics2D.OverlapCircleAll(gameObject.transform.position, traceRange);
            foreach (Collider2D collider in collider2D)
            {
                if (collider.CompareTag("Player") && var == 0)
                {
                    if (collider.transform.position.x - transform.position.x < 0)
                    {
                        sprite.flipX = false;
                    }
                    else
                    {
                        sprite.flipX = true;
                    }
                    transform.position = Vector3.MoveTowards(transform.position, collider.transform.position, Time.deltaTime * speed);
                }
            }
            yield break;
        }
        else
        {
            transform.position = gameObject.transform.position;
            bossMainState = (int)BossState.PATTERNCHOOSE;
            animator.SetBool("isDemonTrace", false);
            yield break;
        }
    }

    IEnumerator PatternChoose()
    {
        isCoroutine = true;
        if (!isEnemyDown)
        {
            if (bossPatternNum >= 1 && bossPatternNum <= 25)
            {
                bossMainState = (int)BossState.ATTACK1;
            }
            if (bossPatternNum >= 26 && bossPatternNum <= 50)
            {
                bossMainState = (int)BossState.ATTACK2;
            }
            if (bossPatternNum >= 51 && bossPatternNum <= 70)
            {
                bossMainState = (int)BossState.ATTACK3;
            }
            if (bossPatternNum >= 71 && bossPatternNum <= 95)
            {
                bossMainState = (int)BossState.ATTACK4;
            }
            if (bossPatternNum >= 96 && bossPatternNum <= 100)
            {
                bossMainState = (int)BossState.ATTACK5;
            }
            if (bossPatternNum >= 101 && bossPatternNum <= bossPatternNumMax)
            {
                bossMainState = (int)BossState.ATTACK5;
            }
        }
        else
        {
            bossMainState = (int)BossState.Down;
        }
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossSlimeAttack1()
    {
        isCoroutine = true;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("DemonCleave", true);
        animator.speed = bossMotionSpeed;
        yield return new WaitForSeconds(0.35f / bossMotionSpeed);
        GameObject hitZone = ObjectManager.MakeObject("hitZoneEffectHalf");
        hitZone.transform.localScale = new Vector3(6, 6);
        hitZone.GetComponent<Tail_HitZoneEffect>().hitTime = 0.4f;
        //hitZone.transform.position = new Vector3((gameObject.transform.position.x * 2 + player.transform.position.x) / 3, ((gameObject.transform.position.y - 8) * 2 + player.transform.position.y) / 3);
        //float x = gameObject.transform.position.x - player.transform.position.x;
        //float y = gameObject.transform.position.y - player.transform.position.y;
        hitZone.transform.position = skillHudPos.position;
        float x = skillHudPos.position.x - player.transform.position.x;
        float y = skillHudPos.position.y - player.transform.position.y;
        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        hitZone.transform.position = new Vector3(skillHudPos.position.x - 5 * (Mathf.Abs(x) / x) * (x * x) / (x * x + y * y), skillHudPos.position.y - 5 * (Mathf.Abs(y) / y) * (y * y) / (x * x + y * y));
        hitZone.transform.rotation = rotation;

        Vector3 vec = player.transform.position;

        hitZone.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.35f / bossMotionSpeed);
        StartCoroutine(BossMove(0.2f, 3, vec));
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);


        bossMainState = (int)BossState.STOP;
        animator.SetBool("DemonCleave", false);
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossSlimeAttack2()
    {
        isCoroutine = true;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("DemonCleave", true);
        animator.speed = bossMotionSpeed * 1.5f;


        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        GameObject hitZone = ObjectManager.MakeObject("hitZoneEffectQuarterSmall");
        hitZone.transform.localScale = new Vector3(5, 5);
        hitZone.GetComponent<Tail_HitZoneEffect>().hitTime = 0.3f;
        //hitZone.transform.position = new Vector3((gameObject.transform.position.x * 2 + player.transform.position.x) / 3, ((gameObject.transform.position.y - 8) * 2 + player.transform.position.y) / 3);
        //float x = gameObject.transform.position.x - player.transform.position.x;
        //float y = gameObject.transform.position.y - player.transform.position.y;      
        float x = skillHudPos.position.x - player.transform.position.x;
        float y = skillHudPos.position.y - player.transform.position.y;
        float angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        hitZone.transform.position = new Vector3(skillHudPos.position.x - 6.5f * (Mathf.Abs(x) / x) * (x * x) / (x * x + y * y), skillHudPos.position.y - 6.5f * (Mathf.Abs(y) / y) * (y * y) / (x * x + y * y) + 0.5f);
        hitZone.transform.rotation = rotation;
        hitZone.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        Vector3 vec = player.transform.position;
        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        StartCoroutine(BossMove(0.2f, 2.5f, vec));
        yield return new WaitForSeconds(0.35f / bossMotionSpeed);


        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        hitZone = ObjectManager.MakeObject("hitZoneEffectQuarterSmall");
        hitZone.transform.localScale = new Vector3(5, 5);
        hitZone.GetComponent<Tail_HitZoneEffect>().hitTime = 0.3f;
        //hitZone.transform.position = new Vector3((gameObject.transform.position.x * 2 + player.transform.position.x) / 3, ((gameObject.transform.position.y - 8) * 2 + player.transform.position.y) / 3);
        //x = gameObject.transform.position.x - player.transform.position.x;
        //y = gameObject.transform.position.y - player.transform.position.y;
        x = skillHudPos.position.x - player.transform.position.x;
        y = skillHudPos.position.y - player.transform.position.y;
        angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
        rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        hitZone.transform.position = new Vector3(skillHudPos.position.x - 6.5f * (Mathf.Abs(x) / x) * (x * x) / (x * x + y * y), skillHudPos.position.y - 6.5f * (Mathf.Abs(y) / y) * (y * y) / (x * x + y * y) + 0.5f);
        hitZone.transform.rotation = rotation;
        hitZone.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        vec = player.transform.position;
        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        StartCoroutine(BossMove(0.2f, 2.5f, vec));
        yield return new WaitForSeconds(0.35f / bossMotionSpeed);


        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        hitZone = ObjectManager.MakeObject("hitZoneEffectQuarterSmall");
        hitZone.transform.localScale = new Vector3(5, 5);
        hitZone.GetComponent<Tail_HitZoneEffect>().hitTime = 0.3f;
        //hitZone.transform.position = new Vector3((gameObject.transform.position.x * 2 + player.transform.position.x) / 3, ((gameObject.transform.position.y - 8) * 2 + player.transform.position.y) / 3);
        //x = gameObject.transform.position.x - player.transform.position.x;
        //y = gameObject.transform.position.y - player.transform.position.y;
        x = skillHudPos.position.x - player.transform.position.x;
        y = skillHudPos.position.y - player.transform.position.y;
        angle = Mathf.Atan2(-y, -x) * Mathf.Rad2Deg;
        rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        hitZone.transform.position = new Vector3(skillHudPos.position.x - 6.5f * (Mathf.Abs(x) / x) * (x * x) / (x * x + y * y), skillHudPos.position.y - 6.5f * (Mathf.Abs(y) / y) * (y * y) / (x * x + y * y) + 0.5f);
        hitZone.transform.rotation = rotation;
        hitZone.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        vec = player.transform.position;
        yield return new WaitForSeconds(0.25f / bossMotionSpeed);
        StartCoroutine(BossMove(0.2f, 2.5f, vec));
        yield return new WaitForSeconds(0.35f / bossMotionSpeed);

        animator.speed = bossMotionSpeed;
        bossMainState = (int)BossState.STOP;
        animator.SetBool("DemonCleave", false);
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossSlimeAttack3()
    {
        isCoroutine = true;
        animator.speed = bossMotionSpeed;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("DemonSmash", true);
        yield return new WaitForSeconds(1.5f / bossMotionSpeed);
        GameObject shockWave = ObjectManager.MakeObject("bossShockWave");
        //shockWave.transform.position = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y - 2);
        shockWave.transform.position = skillHudPos.position;
        shockWave.GetComponent<Tail_EnemyBossShockWave>().waveDamage = EnemyAtkDmg * 1.5f;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        bossMainState = (int)BossState.STOP;
        animator.SetBool("DemonSmash", false);
        isCoroutine = false;

        yield break;

    }
    IEnumerator BossSlimeAttack4()
    {
        isCoroutine = true;
        animator.speed = bossMotionSpeed;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("DemonFireBreath", true);
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        float randomPos_X1 = Random.Range(0.0f, 5.0f);
        float randomPos_Y1 = Random.Range(0.0f, 5.0f);
        GameObject hitZone1 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone1.transform.localScale = new Vector3(5, 5);
        hitZone1.transform.position = new Vector2(player.transform.position.x + randomPos_X1, player.transform.position.y + randomPos_Y1);
        hitZone1.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.2f / bossMotionSpeed);
        float randomPos_X2 = Random.Range(0.0f, 5.0f);
        float randomPos_Y2 = Random.Range(0.0f, 5.0f);
        GameObject hitZone2 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone2.transform.localScale = new Vector3(4, 4);
        hitZone2.transform.position = new Vector2(player.transform.position.x + randomPos_X2, player.transform.position.y + randomPos_Y2);
        hitZone2.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.2f / bossMotionSpeed);
        float randomPos_X3 = Random.Range(0.0f, 5.0f);
        float randomPos_Y3 = Random.Range(0.0f, 5.0f);
        GameObject hitZone3 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone3.transform.localScale = new Vector3(7, 7);
        hitZone3.transform.position = new Vector2(player.transform.position.x + randomPos_X3, player.transform.position.y + randomPos_Y3);
        hitZone3.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        float randomPos_X4 = Random.Range(0.0f, 5.0f);
        float randomPos_Y4 = Random.Range(0.0f, 5.0f);
        GameObject hitZone4 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone4.transform.localScale = new Vector3(5, 5);
        hitZone4.transform.position = new Vector2(player.transform.position.x + randomPos_X4, player.transform.position.y + randomPos_Y4);
        hitZone4.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        float randomPos_X5 = Random.Range(0.0f, 5.0f);
        float randomPos_Y5 = Random.Range(0.0f, 5.0f);
        GameObject hitZone5 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone5.transform.localScale = new Vector3(3, 3);
        hitZone5.transform.position = new Vector2(player.transform.position.x + randomPos_X5, player.transform.position.y + randomPos_Y5);
        hitZone5.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        float randomPos_X6 = Random.Range(0.0f, 5.0f);
        float randomPos_Y6 = Random.Range(0.0f, 5.0f);
        GameObject hitZone6 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone6.transform.localScale = new Vector3(6, 6);
        hitZone6.transform.position = new Vector2(player.transform.position.x + randomPos_X6, player.transform.position.y + randomPos_Y6);
        hitZone6.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        float randomPos_X7 = Random.Range(0.0f, 5.0f);
        float randomPos_Y7 = Random.Range(0.0f, 5.0f);
        GameObject hitZone7 = ObjectManager.MakeObject("hitZoneEffect");
        hitZone7.transform.localScale = new Vector3(5, 5);
        hitZone7.transform.position = new Vector2(player.transform.position.x + randomPos_X7, player.transform.position.y + randomPos_Y7);
        hitZone7.GetComponent<Tail_HitZoneEffect>().AOEDamage = EnemyAtkDmg * 1.0f;
        yield return new WaitForSeconds(0.2f / bossMotionSpeed);
        bossMainState = (int)BossState.STOP;
        animator.SetBool("DemonFireBreath", false);
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossSlimeAttack5()
    {
        isCoroutine = true;
        animator.speed = bossMotionSpeed;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("DemonCasting", true);
        monsterSpawner.GetComponent<Tail_BossSkillMonsterSpawner>().isSkillOn = true;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        monsterSpawner.GetComponent<Tail_BossSkillMonsterSpawner>().isSkillOn = true;
        yield return new WaitForSeconds(0.1f / bossMotionSpeed);
        monsterSpawner.GetComponent<Tail_BossSkillMonsterSpawner>().isSkillOn = true;
        yield return new WaitForSeconds(2f / bossMotionSpeed);
        bossMainState = (int)BossState.STOP;
        animator.SetBool("DemonCasting", false);
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossDown()
    {
        isCoroutine = true;
        animator.speed = bossMotionSpeed;
        yield return new WaitForSeconds(0.5f / bossMotionSpeed);
        animator.SetBool("isDemonHit", true);
        yield return new WaitForSeconds(5f / bossMotionSpeed);
        downGauge = EnemyDownGaugeMax;
        EnemyCurrentDownGauge = downGauge;
        isEnemyDown = false;
        bossMainState = (int)BossState.STOP;
        animator.SetBool("isDemonHit", false);
        isCoroutine = false;

        yield break;
    }
    IEnumerator BossHPValue()
    {
        if (!HPChange) // 초기 HP바 0에서부터 보스체력까지 올라가는거 구현용 
        {
            BossHpSlider.value = Mathf.Lerp(BossHpSlider.value, BossHpSlider.maxValue, Time.deltaTime * 5); //선형보간 함수로 체력이 부드럽게 깎임
            if (!HPChangeOnce)
            {
                HPChangeOnce = true;
                Invoke("BossHPValueChange", 1.5f);
            }
        }
        else
        {
            BossHpSlider.value = Mathf.Lerp(BossHpSlider.value, EnemyCurrentHp, Time.deltaTime * 10); //선형보간 함수로 체력이 부드럽게 깎임
            if (enemyHPChange2)
            {
                enemyHPChange2 = false;
                BossHpSlider.transform.GetChild(1).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(255, 0, 255);
            }
        }
        yield break;
    }
    IEnumerator BossDownGaugeValue()
    {
        BossDownGaugeSlider.value = EnemyCurrentDownGauge;
        //BossDownGaugeSlider.value = Mathf.Lerp(BossDownGaugeSlider.value, EnemyCurrentDownGauge, Time.deltaTime * 10); //선형보간 함수로 부드럽게 깎임

        yield break;
    }
    void BossHPValueChange()
    {
        HPChange = true;
    }

    IEnumerator BossMove(float time, float speed, Vector3 playerPosition)
    {
        bossSkillMoving = true;
        bossSkillMovingSpeed = speed;
        PlayerPosition = playerPosition;
        yield return new WaitForSeconds(time);
        bossSkillMoving = false;
        yield break;

    }
}

