using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Tail_GameManager : MonoBehaviour
{
    [HideInInspector] public Tail_Player player;
    [HideInInspector] public Tail_SceneControl sceneControl;
    //[HideInInspector] public Tail_MonsterSpawner monsterSpawner;
    [HideInInspector] Tail_UIManager tail_UIManager;
    [HideInInspector] Tail_DataBox DataBox;
    [HideInInspector] Tail_ObjectManager ObjectManager;
    public Camera subCamera;

    [HideInInspector] public int monsterTotal; // 스테이지 총 몬스터 수
    [HideInInspector] public static int monsterFieldCount; // 현재 필드 위 몬스터 수  

    public float initialSpawnDealy; // 초기 스폰 딜레이
    public bool isBossSpawnOk;  // 보스 스폰되도 되는지 확인
    public static bool isBossDead;  // 보스 죽었는지 확인

    GameObject enemyBoss; // 보스 위치 저장목적
    [HideInInspector] public float time_var;  // 시간 계산 저장용 값 
    [HideInInspector] public float time_var2;  // 시간 계산 저장용 값 

    [HideInInspector] public float tailGauge;

    public static Tail_GameManager tail_GameManager;
    public static Tail_GameManager GetInstance_GameManager() { return tail_GameManager; } // 다른 매니저에서 불러오는 함수 

    Tail_InputManager _input = new Tail_InputManager();
    Tail_ResourceManager _resource = new Tail_ResourceManager();
    public static Tail_InputManager InputManager() { return tail_GameManager._input; }
    public static Tail_ResourceManager ResourceManager() { return tail_GameManager._resource; }

    // 업적
    public static int MonsterDeadCNT;   // 이번 스테이지 에서 몬스터 죽은 횟수
    public static int TailGetCNT;   // 이번 스테이지에서 꼬리 획득 횟수
    public static int EliteMonsterDeadCNT;     // 이번 스테이지에서 엘리트몹 죽은 횟수
    GameObject AchivementBox;
    Dictionary<int, string> inGameAchivement;
    Dictionary<int, string> totalAchivement;
    [HideInInspector] public bool[] isInGameAchivement = new bool[(int)AchiveNum.AchiveNum];    // Stage업적 true false 용도  스테이지 클리어 후 정산 용, 
    [HideInInspector] public bool[] isTotalGameAchivement = new bool[(int)AchiveNum.AchiveNum];  // Total업적 true false 용도  스테이지 클리어 후 정산 용
    [HideInInspector] public int Achive_step;
    Tail_Achivement_Kill tail_Achivement_Kill;    // enum형 저장용
    Text AchiveText1; // 업적 텍스트
    bool isclear;   // 클리어시 중복실행방지용
    string AchText1, AchText2, AchText3, AchStageTextSave, AchGameTextSave; // 텍스트 저장용
    [HideInInspector] public string AchStageText, AchGameText;
    int achiveStack;

    //업적 스테이지 진입시 초기화 x
    public static int TotalAccumulDMG;     // 게임전체 누적데미지 , 차후 long형으로 누적량 커질거 대비
    public static int TotalMaxDMG;          // 게임전체 Max데미지
    public static int TotalMonsterDeadCNT;  // 게임전체 몬스터죽은 횟수
    public static int Total_Candy;  //총 보유 캔디
    public static int Total_Cake;   // 총 보유 케이크
    public static bool[] CheckisTotalGameAchivement = new bool[(int)AchiveNum.AchiveNum]; // Total 업적 불러왔을때 이게 이미 깬건지 판단
    public static bool[] CheckisTotalGameBonus = new bool[(int)BonusNum.BonusNum]; // Store에서 보너스 구입한건지 저장 용도, 일단 300개로 지정 몇개할지는 몰?루

    // UI
    GameObject comboPanel;
    RectTransform comboPanelPos;
    float comboPanelPos_x, comboPanelPos_y;
    [HideInInspector] public Text comboText;
    [HideInInspector] public Text LoadingTipText;   // 로딩화면에서 생성할 팁
    [HideInInspector] public int LoadingTipNum;   // 표시할 팁번호
    [HideInInspector] public GameObject LoadingPanel; // 로딩 화면, 로딩gif 넣을예정
    [HideInInspector] Slider LoadingSlider;  // 로딩진행바
    [HideInInspector] public bool isLoading; // 로딩중인지
    [HideInInspector] public bool isLoadingEnd; // 로딩이 끝났는지
    [HideInInspector] public float LoadingTime;
    [HideInInspector] public Text AwakeEnemyCntText;   // 현재 남아있는 몬스터수 표시할 텍스트
    int combo;
    float comboTime;
    Slider TailGagueSlider;
    int TailGaugeCnt;                                     // 공격시 획득 가능한 꼬리 획득 게이지
    float TailGaugeCount;
    float TailGaugeCountVar;
    [HideInInspector] public float tailActiveGaugeMax;       // Max 꼬리활성화 버튼 게이지 
    [HideInInspector] public float tailActiveGaugeCurrent;   // 현재 꼬리활성화 버튼 게이지
    [HideInInspector] float tailActiveGaugeCurrent_Var;   // 현재 꼬리활성화 버튼 게이지 저장용
    [HideInInspector] public int tailActiveGaugeMiniActive;    // 꼬리활성화 스택 저장용 미니 버튼 활성화 수 값    
    [HideInInspector] public Image TailActiveGaugeImageBig;
    [HideInInspector] public Image TailActiveGaugeImageBig2;
    [HideInInspector] public GameObject TailActiveGaugePanelSmall1;
    [HideInInspector] public GameObject TailActiveGaugePanelSmall2;

    GameObject TailSelectPanel;         // 룰렛 꼬리 선택판
    [HideInInspector] public Image[] TailSelectImage_1;   // 룰렛 이미지1
    [HideInInspector] public Image[] TailSelectImage_2;
    [HideInInspector] public Image[] TailSelectImage_3;
    [HideInInspector] public GameObject[] TailCost1;      // 꼬리 코스트 별로 나누기 위한 배열
    [HideInInspector] public GameObject[] TailCost2;
    [HideInInspector] public GameObject[] TailCost3;
    float mixTime, val;
    int mixCount;
    bool isTailMix;
    [HideInInspector] public GameObject TailCostSave1;
    [HideInInspector] public GameObject TailCostSave2;
    [HideInInspector] public GameObject TailCostSave3;

    int val1, val2, val3;
    GameObject TailSlotPanel1;
    GameObject TailSlotPanel2;
    GameObject TailSlotPanel3;
    RectTransform TailSlotPanelPos1;
    RectTransform TailSlotPanelPos2;
    RectTransform TailSlotPanelPos3;

    // 재화
    public static int Stage_Candy;  //스테이지에서 획득한 캔디
    public static int Stage_Cake;   // 스테이지에서 획득한 케이크

    // 언락
    public static bool isDashUnlock;
    public static bool isTailChargeAttackUnlock;
    public static bool isStackAttackUnlock;

    // 냉장고용
    [HideInInspector] public GameObject GetEnemyTailPanel;
    [HideInInspector] public GameObject EnemyBagPanel;
    [HideInInspector] public Image GetEnemyImage;   // 현재 부딪힌 적 이미지
    [HideInInspector] public Text GetEnemyText;    // Get 혹은 FULL 로 표시 예정
    [HideInInspector] public bool isGetEnemy; // 현재 collision 부딪힌 상태인지 체크용
    private int EnemyBagItemNum;    //  가방안의 정보 수 (칸 갯수)
    private string[] EnemyBagItem; // 가방 안의 정보 
    [HideInInspector] public GameObject MaskImage;


    ///////////////////////////////////////////////////////////////////
    /// mobile
    ///////////////////////////////////////////////////////////////////
    [HideInInspector] public bool isTailChoiceButton1Click; // 룰렛 클릭하는버튼용
    [HideInInspector] public bool isTailChoiceButton2Click;
    [HideInInspector] public bool isTailChoiceButton3Click;
    bool isCanClickButton; // 룰렛 돌아가는중인지 판단해서 버튼 눌릴수있게


    [HideInInspector] public Tail_BackGroundMusic backGroundAudioController;


    GameObject BossHpSliderPanel;           //보스체력바
    GameObject BossDownGaugeSliderPanel;    //보스다운게이지바


    enum Texts
    {
        Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, comboText,
        AchiveText1, ClearStageAchiveText, ClearGameAchiveText, ClearCandyText, ClearCakeText,
        LoadingTipText, AwakeEnemyCntText, GetEnemyText
    }
    enum GameObjects
    {
        Panel1, Panel2, Panel3, GameClearPanel, Panel5, Panel6, comboPanel, TailSelectPanel,
        TailSlotPanel1, TailSlotPanel2, TailSlotPanel3, GameClearAchivePanel, PausePanel,
        TailActiveGaugePanelSmall1, TailActiveGaugePanelSmall2, ClearBlackPanel, LoadingPanel,
        GetEnemyTailPanel, EnemyBagPanel, BossHpSliderPanel, BossDownGaugeSliderPanel
    }
    enum Images
    {
        SolarBeamStar_1, SolarBeamStar_2, SolarBeamStar_3,
        IronTailStar_1, IronTailStar_2, IronTailStar_3,
        SuperSonicTailImage_1, SuperSonicTailImage_2, SuperSonicTailImage_3,
        TailSelectImage_11, TailSelectImage_12, TailSelectImage_13, TailSelectImage_14, TailSelectImage_15,
        TailSelectImage_21, TailSelectImage_22, TailSelectImage_23, TailSelectImage_24, TailSelectImage_25,
        TailSelectImage_31, TailSelectImage_32, TailSelectImage_33, TailSelectImage_34, TailSelectImage_35,
        TailActiveGaugeImageBig, TailActiveGaugeImageBig2, GetEnemyImage
    }
    enum Sliders
    {
        TailGagueSlider, TailDurationGagueSlider, LoadingSlider
    }


    private void Awake()
    {
        Application.targetFrameRate = 60; // 프레임 고정
        Clear();
        // static 값 초기화
        GameStatusLoad();
        try
        {
            GameObject go = GameObject.Find("GameManager");
            tail_GameManager = go.GetComponent<Tail_GameManager>();
        }
        catch
        {
            Debug.Log("CannotFind GameManager");
        }
    }

    void Start()
    {
        player = Tail_Player.GetInstance_Player();          // Player 가져옴
        //monsterSpawner = Tail_MonsterSpawner.GetInstance_MonsterSpawner();
        sceneControl = Tail_SceneControl.GetInstance_SceneControl();
        tail_UIManager = Tail_UIManager.GetInstance_UIManager();
        DataBox = Tail_DataBox.GetInstance_DataManager();
        ObjectManager = Tail_ObjectManager.GetInstance_ObjectManager();
        try
        {
            AchivementBox = GameObject.Find("AchivementBox");    // 업적생성용박스 Find 해서 가져오기
            inGameAchivement = AchivementBox.GetComponent<Tail_Achievement>().inGameAchivement;
            totalAchivement = AchivementBox.GetComponent<Tail_Achievement>().totalAchivement;

        }
        catch
        {
            Debug.Log("CannotFind AchivementBox");
        }

        monsterFieldCount = 0;
        tailActiveGaugeMax = 100; // 꼬리 공격 활성화 게이지 총량 100설정
        comboText = tail_UIManager.Get<Text>((int)Texts.comboText);
        LoadingTipText = tail_UIManager.Get<Text>((int)Texts.LoadingTipText);
        LoadingPanel = tail_UIManager.Get<GameObject>((int)GameObjects.LoadingPanel);
        LoadingSlider = tail_UIManager.Get<Slider>((int)Sliders.LoadingSlider);
        LoadingSlider.GetComponent<Slider>().value = 0;
        AwakeEnemyCntText = tail_UIManager.Get<Text>((int)Texts.AwakeEnemyCntText);
        comboPanel = tail_UIManager.Get<GameObject>((int)GameObjects.comboPanel);
        comboPanelPos = comboPanel.GetComponent<RectTransform>();
        comboText.gameObject.SetActive(false);
        comboPanelPos_x = comboPanelPos.anchoredPosition.x;
        comboPanelPos_y = comboPanelPos.anchoredPosition.y;
        TailGagueSlider = tail_UIManager.Get<Slider>((int)Sliders.TailGagueSlider);
        TailGagueSlider.GetComponent<Slider>().value = 0;
        TailSelectPanel = tail_UIManager.Get<GameObject>((int)GameObjects.TailSelectPanel);
        TailSlotPanel1 = tail_UIManager.Get<GameObject>((int)GameObjects.TailSlotPanel1);
        TailSlotPanel2 = tail_UIManager.Get<GameObject>((int)GameObjects.TailSlotPanel2);
        TailSlotPanel3 = tail_UIManager.Get<GameObject>((int)GameObjects.TailSlotPanel3);
        TailActiveGaugePanelSmall1 = tail_UIManager.Get<GameObject>((int)GameObjects.TailActiveGaugePanelSmall1);
        TailActiveGaugePanelSmall2 = tail_UIManager.Get<GameObject>((int)GameObjects.TailActiveGaugePanelSmall2);
        GetEnemyTailPanel = tail_UIManager.Get<GameObject>((int)GameObjects.GetEnemyTailPanel);
        EnemyBagPanel = tail_UIManager.Get<GameObject>((int)GameObjects.EnemyBagPanel);
        TailSlotPanelPos1 = TailSlotPanel1.GetComponent<RectTransform>();
        TailSlotPanelPos2 = TailSlotPanel2.GetComponent<RectTransform>();
        TailSlotPanelPos3 = TailSlotPanel3.GetComponent<RectTransform>();
        TailSelectImage_1[0] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_11);
        TailSelectImage_1[1] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_12);
        TailSelectImage_1[2] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_13);
        TailSelectImage_1[3] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_14);
        TailSelectImage_1[4] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_15);
        TailSelectImage_2[0] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_21);
        TailSelectImage_2[1] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_22);
        TailSelectImage_2[2] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_23);
        TailSelectImage_2[3] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_24);
        TailSelectImage_2[4] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_25);
        TailSelectImage_3[0] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_31);
        TailSelectImage_3[1] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_32);
        TailSelectImage_3[2] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_33);
        TailSelectImage_3[3] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_34);
        TailSelectImage_3[4] = tail_UIManager.Get<Image>((int)Images.TailSelectImage_35);
        TailActiveGaugeImageBig = tail_UIManager.Get<Image>((int)Images.TailActiveGaugeImageBig);
        TailActiveGaugeImageBig2 = tail_UIManager.Get<Image>((int)Images.TailActiveGaugeImageBig2);
        GetEnemyImage = tail_UIManager.Get<Image>((int)Images.GetEnemyImage);
        TailCost1 = Tail_TailSpawner.GetInstance_Tail_TailSpawner().newTailCost1;  // tailspawner에 있는 꼬리코스트1[] 가져옴
        TailCost2 = Tail_TailSpawner.GetInstance_Tail_TailSpawner().newTailCost2;  // tailspawner에 있는 꼬리코스트2[] 가져옴
        TailCost3 = Tail_TailSpawner.GetInstance_Tail_TailSpawner().newTailCost3;  // tailspawner에 있는 꼬리코스트3[] 가져옴
        AchiveText1 = tail_UIManager.Get<Text>((int)Texts.AchiveText1);
        GetEnemyText = tail_UIManager.Get<Text>((int)Texts.GetEnemyText);
        BossHpSliderPanel= tail_UIManager.Get<GameObject>((int)GameObjects.BossHpSliderPanel);
        BossDownGaugeSliderPanel = tail_UIManager.Get<GameObject>((int)GameObjects.BossDownGaugeSliderPanel);

        if (Tail_DataBox.initialRouletteCNT > 0)
        {
            TailGaugeCountVar += Tail_DataBox.initialRouletteCNT;
        }
        isTailChoiceButton1Click = false;
        isTailChoiceButton2Click = false;
        isTailChoiceButton3Click = false;
        isCanClickButton = false;
        EnemyBagItemNum = 7;
        EnemyBagItem = new string[EnemyBagItemNum];
        MaskImage = Resources.Load<GameObject>("Tail_Prefab/MaskImage");


        GameObject backGroundAudio = GameObject.Find("BackGroundAudioController");
        backGroundAudioController = backGroundAudio.GetComponent<Tail_BackGroundMusic>();
        backGroundAudioController.PlaySound("BATTLE1");

        // 게임 시작시 선택한 스테이지에 따라 플레이어 위치 이동
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name == "[Tail]StageScene")
        {
            switch (Tail_Scene0Control.StageNumer)
            {
                case 11:
                    player.transform.position = new Vector2(0, 0);
                    break;
                case 12:
                    player.transform.position = new Vector2(0, 200);
                    break;
                case 13:
                    player.transform.position = new Vector2(0, 400);
                    break;
                default:
                    break;
            }
        }

    }

    void Update()
    {
        if (!isLoadingEnd && isLoading == false) // 처음 시작시 로딩코루틴 한번만 시작
        {
            StartCoroutine(NowLoading());
        }
        if (!isLoadingEnd)  // 로딩끝나기 전까지 계속 진입
        {
            LoadingSlider.GetComponent<Slider>().value = LoadingTime / 100;
            Time.timeScale = 0;
            return;
        }
        else //로딩 끝날시 시간 원복
        {
            if (LoadingPanel.activeSelf == true)
            {
                Time.timeScale = 1;
                LoadingPanel.SetActive(false);
            }
        }



        InputManager().OnUpdate();


        time_var -= Time.deltaTime;
        time_var2 -= Time.deltaTime;

        if (time_var2 < 0)   // 0.1초마다 돌아가는 타이머역할
        {
            time_var2 = 0.1f;  // 0.1초마다
            if (player.isTimer_tailActive == false)
            {
                tailActiveGaugeCurrent += 0.5f;   // 꼬리 공격 활성화 버튼게이지 1초마다 5씩증가
            }
        }

        if (time_var < 0)   // 1초마다 돌아가는 타이머역할
        {
            //enemies = GameObject.FindGameObjectsWithTag("Enemy");  // 1초마다 필드위의 몬스터 수 찾음
            //monsterFieldCount = enemies.Length;

            StartCoroutine(CheckAchivement());   // 1초마다 업적확인
            time_var = 1;  // 1초마다
        }


        //if (monsterFieldCount <= 0 && monsterFieldCount > -5)      // 몬스터 죽을때마다 감소 0일시 소환 명령실행  -5는 큰 의미는 없음
        //{
        //    if (initialSpawnDealy > 0)   // 게임시작시 초기 스폰 딜레이
        //    {
        //        initialSpawnDealy -= Time.deltaTime;
        //    }
        //    else
        //    {
        //        StartCoroutine(MonsterSpawn());
        //        initialSpawnDealy = 1.5f; // 몬스터 죽고나서 바로 젠안되게 텀
        //    }
        //}

        //if (monsterFieldCount < -5)     // 보스 죽을시 count -10설정
        //{

        //    StageClear();
        //    sceneControl.GetComponent<Tail_SceneControl>().isClear = true;

        //}

        if (comboTime >= 0.1f)          // new 로 하면 엄청 메모리 잡아먹을텐데 수정필요!!!
        {
            if (combo < 10)
            {
                comboText.fontSize = 40;
                comboText.color = new Color(255f / 255f, 168f / 255f, 0f, 1.5f - 31 / Mathf.Round((comboTime + 3) * 10));
            }
            else if (combo >= 10 && combo < 20)
            {
                comboText.fontSize = 45;
                comboText.color = new Color(255f / 255f, 30f / 255f, 0f, 1.5f - 31 / Mathf.Round((comboTime + 3) * 10));
            }
            else if (combo >= 20)
            {
                comboText.fontSize = 50;
                comboText.color = new Color(212f / 255f, 0f / 255f, 255f / 255f, 1.5f - 31 / Mathf.Round((comboTime + 3) * 10));
            }
            comboPanelPos.anchoredPosition = new Vector2(comboPanelPos_x, comboPanelPos_y + 200 / (comboTime + 2) - 40);
        }

        if (player.combo != combo)
        {
            if (player.combo != 0)
            {
                comboText.gameObject.SetActive(true);
                combo = player.combo;
                comboText.text = combo.ToString() + " HitCombo";
                comboTime = 3f;
                //if (combo < 10)
                //{
                //    comboText.fontSize = 40;
                //    comboText.color = new Color(255f / 255f, 168f / 255f, 0f);
                //}
                //else if (combo >= 10 && combo < 20)
                //{
                //    comboText.fontSize = 45;
                //    comboText.color = new Color(255f / 255f, 30f / 255f, 0f);
                //}
                //else if (combo >= 20)
                //{
                //    comboText.fontSize = 50;
                //    comboText.color = new Color(212f / 255f, 0f / 255f, 255f / 255f);
                //}

                //StartCoroutine(ComboTextEffect());
                StartCoroutine(ComboTextOff());

            }
        }
        if (comboTime >= 0)
        {
            comboTime -= Time.deltaTime;
        }
        //if (TailGaugeVar != player.tailGauge)  // Tail 획득 게이지 / 기본 100, 1회 획득당 필요치 20증가 
        //{
        //    TailGaugeVar = player.tailGauge;

        //    if (player.tailGauge >= 100 + TailGaugeCount*20) 
        //    {
        //        player.tailGauge = 0;
        //        TailGaugeVar = 0;
        //        TailGaugeCount++;
        //        TailGaugeCountVar++;
        //    }
        //    if (TailGaugeVar < 100 + TailGaugeCount * 20)
        //    {
        //        TailGagueSlider.GetComponent<Slider>().value = TailGaugeVar / (100 + TailGaugeCount * 20);
        //    }
        //}
        if (TailGaugeCnt != player.tailGaugeCnt)  // Tail 획득 게이지 / 기본 100
        {
            TailGaugeCnt = player.tailGaugeCnt;
            if (combo < 10)
            {
                tailGauge += player.tailGaugeCnt * 5;
            }
            else if (combo < 20 && combo >= 10)
            {
                tailGauge += player.tailGaugeCnt * 10;
            }
            else if (combo > 30)
            {
                tailGauge += player.tailGaugeCnt * 15;
            }
            TailGaugeCnt = 0;
            player.tailGaugeCnt = 0;
            if (tailGauge >= 100)
            {
                tailGauge -= 100;
                TailGaugeCount++;
                TailGaugeCountVar++;
            }
            if (tailGauge < 100)
            {
                TailGagueSlider.GetComponent<Slider>().value = tailGauge / 100;
            }
        }

        if (TailGaugeCountVar >= 1)  // 게이지 가득찰시 꼬리 선택 (누적된 값이 0될때까지)
        {
            //TailSelectPanel.SetActive(true); // 임시로 안켜지게
            if (isTailMix == false)
            {
                mixTime = 1.5f;
                val1 = Random.Range(0, 4);
                val2 = Random.Range(0, 4);
                val3 = Random.Range(0, 4);
                StartCoroutine(TailMix());
                StartCoroutine(SlotMove1(val1));
                StartCoroutine(SlotMove2(val2));
                StartCoroutine(SlotMove3(val3));

            }
            //if (Input.GetKey(KeyCode.Alpha1)|| Input.GetKey(KeyCode.Alpha2)|| Input.GetKey(KeyCode.Alpha3))   // 꼬리 선택시 꼬리 얻을수 있게
            //{
            //    if (mixTime < 0)
            //    {
            //        if (Input.GetKey(KeyCode.Alpha1))
            //        {
            //            GameObject Pool = Instantiate(TailCostSave1, player.gameObject.transform.position, transform.rotation);
            //        }
            //        else if (Input.GetKey(KeyCode.Alpha2))
            //        {
            //            GameObject Pool = Instantiate(TailCostSave2, player.gameObject.transform.position, transform.rotation);
            //        }
            //        else if (Input.GetKey(KeyCode.Alpha3))
            //        {
            //            GameObject Pool = Instantiate(TailCostSave3, player.gameObject.transform.position, transform.rotation);
            //        }
            //        TailSlotPanelPos1.transform.localPosition = new Vector3(0, 0, 0);
            //        TailSlotPanelPos2.transform.localPosition = new Vector3(0, 0, 0);
            //        TailSlotPanelPos3.transform.localPosition = new Vector3(0, 0, 0);
            //        TailGaugeCountVar--;
            //        isTailMix = false;
            //    }
            //}
            if (mixTime < 0)    // 꼬리 선택시 꼬리 얻을수 있게
            {
                if (!isCanClickButton)
                {
                    isCanClickButton = true;
                }
                if (isTailChoiceButton1Click || isTailChoiceButton2Click || isTailChoiceButton3Click) // 꼬리 선택시 꼬리 얻을수 있게
                {
                    if (isTailChoiceButton1Click)
                    {
                        isTailChoiceButton1Click = false;
                        isCanClickButton = false;
                        GameObject Pool = Instantiate(TailCostSave1, player.gameObject.transform.position, transform.rotation);
                    }
                    else if (isTailChoiceButton2Click)
                    {
                        isTailChoiceButton2Click = false;
                        isCanClickButton = false;
                        GameObject Pool = Instantiate(TailCostSave2, player.gameObject.transform.position, transform.rotation);
                    }
                    else if (isTailChoiceButton3Click)
                    {
                        isTailChoiceButton3Click = false;
                        isCanClickButton = false;
                        GameObject Pool = Instantiate(TailCostSave3, player.gameObject.transform.position, transform.rotation);
                    }
                    TailSlotPanelPos1.transform.localPosition = new Vector3(0, 0, 0);
                    TailSlotPanelPos2.transform.localPosition = new Vector3(0, 0, 0);
                    TailSlotPanelPos3.transform.localPosition = new Vector3(0, 0, 0);
                    TailGaugeCountVar--;
                    isTailMix = false;
                }
            }
            else
            {
                mixTime -= Time.deltaTime;
            }
        }
        else
        {
            TailSelectPanel.SetActive(false);
        }
        if (player.isTimer_tailActive == false) // 꼬리활성화가 안되어있을때
        {
            if (tailActiveGaugeCurrent_Var != tailActiveGaugeCurrent)    // 꼬리 공격활성화 버튼 게이지 변화시,
            {
                tailActiveGaugeCurrent_Var = tailActiveGaugeCurrent;
                if (tailActiveGaugeCurrent > tailActiveGaugeMax)
                {
                    if (tailActiveGaugeMiniActive >= 2)                 // 미니 버튼이 두개(전체) 활성화 되고, 게이지량 모두 채워진 상태면, 더이상 증가 X
                    {
                        tailActiveGaugeCurrent = tailActiveGaugeMax;
                    }
                    else
                    {
                        if (tailActiveGaugeMiniActive == 0)
                        {
                            TailActiveGaugePanelSmall1.SetActive(true);
                        }
                        else if (tailActiveGaugeMiniActive == 1)
                        {
                            TailActiveGaugePanelSmall2.SetActive(true);
                        }
                        tailActiveGaugeCurrent -= tailActiveGaugeMax;
                        tailActiveGaugeMiniActive++;
                    }
                }
                TailActiveGaugeImageBig.fillAmount = tailActiveGaugeCurrent / tailActiveGaugeMax;
            }
        }
        else
        {
            TailActiveGaugeImageBig.fillAmount = 0;
            TailActiveGaugeImageBig2.fillAmount = player.timer_tailActive / 7;  // 꼬리 활성화 게이지 감소 효과 , 현재 7초로 되어있어서
        }

        if (isBossDead == true)     // 보스 죽었을때 카메라 이동, 줌인 효과, 시간 느려짐
        {
            isBossDead = false;
            StartCoroutine(BossDeadEffect());
            StageClear();
            sceneControl.GetComponent<Tail_SceneControl>().isClear = true;
        }

        if (ObjectManager.AwakeEnemyCntNum >= 0)
        {
            AwakeEnemyCntText.text = "X " + ObjectManager.AwakeEnemyCntNum.ToString();
        }
    }

    public void StageClear()    // 스테이지 클리어시 값 저장
    {
        if (isclear == false)
        {
            isclear = true;
            int candycount = 0;
            int cakecount = 0;
            StartCoroutine(CheckAchivement2()); // 총업적 한번 체크
            for (int i = 0; i < (int)AchiveNum.AchiveNum; i++) // 50까지(업적 총 수가 50보다 크면 50 이상으로 증가)
            {
                if (isInGameAchivement[i] == true)
                {
                    candycount++;
                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == i)   // i번째 키(Key = 왼쪽 int 형)면
                        {
                            AchStageTextSave = pair.Value; // 0번 키에 해당하는 string 써줌(Value =오른쪽 string형)
                        }
                    }
                    // 결과창에 클리어 업적 표시용으로 string 저장
                    if (candycount == 1)       //   첫번째 저장시,
                    {
                        AchStageText = AchStageTextSave;
                    }
                    else
                    {
                        AchStageText = AchStageText + "," + AchStageTextSave;   // 두번째부턴 split 으로 짜르게 ,, 로 구분
                    }
                }

                if (isTotalGameAchivement[i] == true)
                {
                    cakecount++;
                    foreach (KeyValuePair<int, string> pair in totalAchivement)
                    {
                        if (pair.Key == i)   // i번째 키(Key = 왼쪽 int 형)면
                        {
                            AchGameTextSave = pair.Value; // 0번 키에 해당하는 string 써줌(Value =오른쪽 string형)
                        }
                    }
                    // 결과창에 클리어 업적 표시용으로 string 저장
                    if (cakecount == 1)       //   첫번째 저장시,
                    {
                        AchGameText = AchGameTextSave;
                    }
                    else
                    {
                        AchGameText = AchGameText + "," + AchGameTextSave;   // 두번째부턴 split 으로 짜르게 ,, 로 구분
                    }
                }
            }
            Stage_Candy = candycount;
            Stage_Cake = cakecount;
            Total_Candy += candycount;
            Total_Cake += cakecount;
            Tail_Scene0Control.RabbitUnlock = true;
            GameStatusSave(); // 클리어시 누적값 저장
        }
    }


    IEnumerator MonsterSpawn()
    {
        //monsterSpawner.GetComponent<Tail_MonsterSpawner>().SpawnCommand = true;
       // monsterFieldCount = monsterSpawner.GetComponent<Tail_MonsterSpawner>().SpawnCountMax;   // 1회 스폰시 스폰하는 몬스터수 
        yield break;
    }
    IEnumerator ComboTextOff()
    {
        yield return new WaitForSeconds(3f);
        if (comboTime < 0)
        {

            comboText.gameObject.SetActive(false);
            player.combo = 0;
            combo = 0;
        }
        yield break;
    }
    IEnumerator TailMix()  // 꼬리게이지 max시 꼬리 룰렛 1번~3번 5가지 임의로 선택, val에 해당하는 순서 최종선택
    {
        isTailMix = true;
        mixCount = 0;
        while (mixCount <= 3)
        {
            int k1, k2, k3;
            k1 = Random.Range(1, 101);
            k2 = Random.Range(1, 101);
            k3 = Random.Range(1, 101);
            if (k1 <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {
                k1 = Random.Range(0, TailCost1.Length);
                TailSelectImage_1[mixCount].sprite = TailCost1[k1].gameObject.GetComponent<Image>().sprite;
                TailSelectImage_1[mixCount].color = TailCost1[k1].gameObject.GetComponent<Image>().color;
                if (mixCount == val1)
                {
                    TailCostSave1 = TailCost1[k1];
                }
            }
            else if (k1 > 80 && k1 <= 95)
            {
                k1 = Random.Range(0, TailCost2.Length);
                TailSelectImage_1[mixCount].sprite = TailCost2[k1].gameObject.GetComponent<Image>().sprite;
                TailSelectImage_1[mixCount].color = TailCost2[k1].gameObject.GetComponent<Image>().color;
                if (mixCount == val1)
                {
                    TailCostSave1 = TailCost2[k1];
                }
            }
            else if (k1 > 95)
            {
                k1 = Random.Range(0, TailCost3.Length);
                TailSelectImage_1[mixCount].sprite = TailCost3[k1].gameObject.GetComponent<Image>().sprite;
                TailSelectImage_1[mixCount].color = TailCost3[k1].gameObject.GetComponent<Image>().color;
                if (mixCount == val1)
                {
                    TailCostSave1 = TailCost3[k1];
                }
            }

            if (k2 <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {
                k2 = Random.Range(0, TailCost1.Length);
                TailSelectImage_2[mixCount].sprite = TailCost1[k2].GetComponent<Image>().sprite;
                TailSelectImage_2[mixCount].color = TailCost1[k2].gameObject.GetComponent<Image>().color;
                if (mixCount == val2)
                {
                    TailCostSave2 = TailCost1[k2];
                }

            }
            else if (k2 > 80 && k2 <= 95)
            {
                k2 = Random.Range(0, TailCost2.Length);
                TailSelectImage_2[mixCount].sprite = TailCost2[k2].GetComponent<Image>().sprite;
                TailSelectImage_2[mixCount].color = TailCost2[k2].gameObject.GetComponent<Image>().color;
                if (mixCount == val2)
                {
                    TailCostSave2 = TailCost2[k2];
                }
            }
            else if (k2 > 95)
            {
                k2 = Random.Range(0, TailCost3.Length);
                TailSelectImage_2[mixCount].sprite = TailCost3[k2].GetComponent<Image>().sprite;
                TailSelectImage_2[mixCount].color = TailCost3[k2].gameObject.GetComponent<Image>().color;
                if (mixCount == val2)
                {
                    TailCostSave2 = TailCost3[k2];
                }
            }
            if (k3 <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {
                k3 = Random.Range(0, TailCost1.Length);
                TailSelectImage_3[mixCount].sprite = TailCost1[k3].GetComponent<Image>().sprite;
                TailSelectImage_3[mixCount].color = TailCost1[k3].gameObject.GetComponent<Image>().color;
                if (mixCount == val3)
                {
                    TailCostSave3 = TailCost1[k3];
                }
            }
            else if (k3 > 80 && k3 <= 95)
            {
                k3 = Random.Range(0, TailCost2.Length);
                TailSelectImage_3[mixCount].sprite = TailCost2[k3].GetComponent<Image>().sprite;
                TailSelectImage_3[mixCount].color = TailCost2[k3].gameObject.GetComponent<Image>().color;
                if (mixCount == val3)
                {
                    TailCostSave3 = TailCost2[k3];
                }
            }
            else if (k3 > 95)
            {
                k3 = Random.Range(0, TailCost3.Length);
                TailSelectImage_3[mixCount].sprite = TailCost3[k3].GetComponent<Image>().sprite;
                TailSelectImage_3[mixCount].color = TailCost3[k3].gameObject.GetComponent<Image>().color;
                if (mixCount == val3)
                {
                    TailCostSave3 = TailCost3[k3];
                }
            }
            mixCount++;
        }
        if (mixCount == 4)
        {
            TailSelectImage_1[4].sprite = TailSelectImage_1[0].sprite;
            TailSelectImage_1[4].color = TailSelectImage_1[0].color;
            TailSelectImage_2[4].sprite = TailSelectImage_2[0].sprite;
            TailSelectImage_2[4].color = TailSelectImage_2[0].color;
            TailSelectImage_3[4].sprite = TailSelectImage_3[0].sprite;
            TailSelectImage_3[4].color = TailSelectImage_3[0].color;

        }
        yield break;
    }
    IEnumerator SlotMove1(int val)    // 슬롯 돌아가게 하는 함수
    {
        for (int i = 1; i < 41 + val * 10; i++)
        {
            TailSlotPanelPos1.transform.localPosition -= new Vector3(0, 10f, 0);
            if (TailSlotPanelPos1.transform.localPosition.y < -400f)
            {
                TailSlotPanelPos1.transform.localPosition += new Vector3(0, 400f, 0);
            }
            yield return new WaitForSeconds(0.02f);
        }
        yield break;
    }
    IEnumerator SlotMove2(int val)
    {
        for (int i = 1; i < 41 + val * 10; i++)
        {
            TailSlotPanelPos2.transform.localPosition -= new Vector3(0, 10f, 0);
            if (TailSlotPanelPos2.transform.localPosition.y < -400f)
            {
                TailSlotPanelPos2.transform.localPosition += new Vector3(0, 400f, 0);
            }
            yield return new WaitForSeconds(0.02f);
        }
        yield break;
    }
    IEnumerator SlotMove3(int val)
    {
        for (int i = 1; i < 41 + val * 10; i++)
        {
            TailSlotPanelPos3.transform.localPosition -= new Vector3(0, 10f, 0);
            if (TailSlotPanelPos3.transform.localPosition.y < -400f)
            {
                TailSlotPanelPos3.transform.localPosition += new Vector3(0, 400f, 0);
            }
            yield return new WaitForSeconds(0.02f);
        }
        yield break;
    }
    IEnumerator CheckAchivement()   // 업적 달성 했는지 확인하는 함수  ... 코드 길이 줄여야되는데?
    {
        var enumList = System.Enum.GetValues(typeof(Tail_Achivement_Kill));
        int k = 0;
        foreach (var list in enumList)
        {
            if (MonsterDeadCNT >= (int)list)
            {
                if (!isInGameAchivement[k])
                {
                    isInGameAchivement[k] = true;

                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == k)
                        {
                            if (AchText1 == null)
                            {
                                AchText1 = pair.Value;
                            }
                            else if (AchText2 == null)
                            {
                                AchText2 = pair.Value;
                            }
                            else if (AchText3 == null)
                            {
                                AchText3 = pair.Value;
                            }
                        }
                    }
                }
            }
            k++;
        }

        enumList = System.Enum.GetValues(typeof(Tail_Achivement_TailGet));
        k = 0;
        foreach (var list in enumList)
        {
            if (k == 0)
            {
                k = 10;     //   업적 번호 지정
            }
            if (player.playerTailGetCNT >= (int)list)
            {
                if (!isInGameAchivement[k])
                {
                    isInGameAchivement[k] = true;

                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == k)
                        {
                            if (AchText1 == null)
                            {
                                AchText1 = pair.Value;
                            }
                            else if (AchText2 == null)
                            {
                                AchText2 = pair.Value;
                            }
                            else if (AchText3 == null)
                            {
                                AchText3 = pair.Value;
                            }
                        }
                    }
                }
            }
            k++;
        }

        enumList = System.Enum.GetValues(typeof(Tail_Achivement_EliteKill));
        k = 0;
        foreach (var list in enumList)
        {
            if (k == 0)
            {
                k = 20;     //   업적 번호 지정
            }
            if (EliteMonsterDeadCNT >= (int)list)
            {
                if (!isInGameAchivement[k])
                {
                    isInGameAchivement[k] = true;

                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == k)
                        {
                            if (AchText1 == null)
                            {
                                AchText1 = pair.Value;
                            }
                            else if (AchText2 == null)
                            {
                                AchText2 = pair.Value;
                            }
                            else if (AchText3 == null)
                            {
                                AchText3 = pair.Value;
                            }
                        }
                    }
                }
            }
            k++;
        }

        enumList = System.Enum.GetValues(typeof(Tail_Achivement_TotalDMG));
        k = 0;
        foreach (var list in enumList)
        {
            if (k == 0)
            {
                k = 30;     //   업적 번호 지정
            }
            if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)list)
            {
                if (!isInGameAchivement[k])
                {
                    isInGameAchivement[k] = true;

                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == k)
                        {
                            if (AchText1 == null)
                            {
                                AchText1 = pair.Value;
                            }
                            else if (AchText2 == null)
                            {
                                AchText2 = pair.Value;
                            }
                            else if (AchText3 == null)
                            {
                                AchText3 = pair.Value;
                            }
                        }
                    }
                }
            }
            k++;
        }


        enumList = System.Enum.GetValues(typeof(Tail_Achivement_MaxDMG));
        k = 0;
        foreach (var list in enumList)
        {
            if (k == 0)
            {
                k = 40;     //   업적 번호 지정
            }
            if (player.headDamage_Maximum >= (int)list || player.tailDamage_Maximum >= (int)list)
            {
                if (!isInGameAchivement[k])
                {
                    isInGameAchivement[k] = true;

                    foreach (KeyValuePair<int, string> pair in inGameAchivement)
                    {
                        if (pair.Key == k)
                        {
                            if (AchText1 == null)
                            {
                                AchText1 = pair.Value;
                            }
                            else if (AchText2 == null)
                            {
                                AchText2 = pair.Value;
                            }
                            else if (AchText3 == null)
                            {
                                AchText3 = pair.Value;
                            }
                        }
                    }
                }
            }
            k++;
        }




        //if (MonsterDeadCNT >= (int)Tail_Achivement_Kill.Kill_num0)        // 몹처치 kill_num0(초기 5로 설정) 이상시
        //{
        //    if (isInGameAchivement[0] != true)
        //    {
        //        isInGameAchivement[0] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 0)   // 0번 키(Key = 왼쪽 int 형)면
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value; // 0번 키에 해당하는 string 써줌(Value =오른쪽 string형)
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value; // AchText1 이 화면에 표시중이면 2번에 저장
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (MonsterDeadCNT >= (int)Tail_Achivement_Kill.Kill_num1)
        //{
        //    if (isInGameAchivement[1] != true)
        //    {
        //        isInGameAchivement[1] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 1)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (MonsterDeadCNT >= (int)Tail_Achivement_Kill.Kill_num2)
        //{
        //    if (isInGameAchivement[2] != true)
        //    {
        //        isInGameAchivement[2] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 2)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (MonsterDeadCNT >= (int)Tail_Achivement_Kill.Kill_num3)
        //{
        //    if (isInGameAchivement[3] != true)
        //    {
        //        isInGameAchivement[3] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 3)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (MonsterDeadCNT >= (int)Tail_Achivement_Kill.Kill_num4)
        //{
        //    if (isInGameAchivement[4] != true)
        //    {
        //        isInGameAchivement[4] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 4)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}

        //if (player.playerTailGetCNT >= (int)Tail_Achivement_TailGet.TailGet_num0)
        //{
        //    if (isInGameAchivement[10] != true)
        //    {
        //        isInGameAchivement[10] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 10)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.playerTailGetCNT >= (int)Tail_Achivement_TailGet.TailGet_num1)
        //{
        //    if (isInGameAchivement[11] != true)
        //    {
        //        isInGameAchivement[11] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 11)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.playerTailGetCNT >= (int)Tail_Achivement_TailGet.TailGet_num2)
        //{
        //    if (isInGameAchivement[12] != true)
        //    {
        //        isInGameAchivement[12] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 12)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.playerTailGetCNT >= (int)Tail_Achivement_TailGet.TailGet_num3)
        //{
        //    if (isInGameAchivement[13] != true)
        //    {
        //        isInGameAchivement[13] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 13)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.playerTailGetCNT >= (int)Tail_Achivement_TailGet.TailGet_num4)
        //{
        //    if (isInGameAchivement[14] != true)
        //    {
        //        isInGameAchivement[14] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 14)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (EliteMonsterDeadCNT >= (int)Tail_Achivement_EliteKill.EliteKill_num0)
        //{
        //    if (isInGameAchivement[20] != true)
        //    {
        //        isInGameAchivement[20] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 20)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (EliteMonsterDeadCNT >= (int)Tail_Achivement_EliteKill.EliteKill_num1)
        //{
        //    if (isInGameAchivement[21] != true)
        //    {
        //        isInGameAchivement[21] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 21)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (EliteMonsterDeadCNT >= (int)Tail_Achivement_EliteKill.EliteKill_num2)
        //{
        //    if (isInGameAchivement[22] != true)
        //    {
        //        isInGameAchivement[22] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 22)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (EliteMonsterDeadCNT >= (int)Tail_Achivement_EliteKill.EliteKill_num3)
        //{
        //    if (isInGameAchivement[23] != true)
        //    {
        //        isInGameAchivement[23] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 23)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (EliteMonsterDeadCNT >= (int)Tail_Achivement_EliteKill.EliteKill_num4)
        //{
        //    if (isInGameAchivement[24] != true)
        //    {
        //        isInGameAchivement[24] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 24)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)Tail_Achivement_TotalDMG.TotalDMG_num0)
        //{
        //    if (isInGameAchivement[30] != true)
        //    {
        //        isInGameAchivement[30] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 30)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)Tail_Achivement_TotalDMG.TotalDMG_num1)
        //{
        //    if (isInGameAchivement[31] != true)
        //    {
        //        isInGameAchivement[31] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 31)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)Tail_Achivement_TotalDMG.TotalDMG_num2)
        //{
        //    if (isInGameAchivement[32] != true)
        //    {
        //        isInGameAchivement[32] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 32)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)Tail_Achivement_TotalDMG.TotalDMG_num3)
        //{
        //    if (isInGameAchivement[33] != true)
        //    {
        //        isInGameAchivement[33] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 33)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}

        //if (player.headDamage_Accumulated + player.tailDamage_Accumulated >= (int)Tail_Achivement_TotalDMG.TotalDMG_num4)
        //{
        //    if (isInGameAchivement[34] != true)
        //    {
        //        isInGameAchivement[34] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 34)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num0 || 
        //    player.tailDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num0)
        //{
        //    if (isInGameAchivement[40] != true)
        //    {
        //        isInGameAchivement[40] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 40)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num1 ||
        //    player.tailDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num1)
        //{
        //    if (isInGameAchivement[41] != true)
        //    {
        //        isInGameAchivement[41] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 41)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num2 ||
        //    player.tailDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num2)
        //{
        //    if (isInGameAchivement[42] != true)
        //    {
        //        isInGameAchivement[42] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 42)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num3 ||
        //    player.tailDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num3)
        //{
        //    if (isInGameAchivement[43] != true)
        //    {
        //        isInGameAchivement[43] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 43)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}
        //if (player.headDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num4 ||
        //    player.tailDamage_Maximum >= (int)Tail_Achivement_MaxDMG.MaxDMG_num4)
        //{
        //    if (isInGameAchivement[44] != true)
        //    {
        //        isInGameAchivement[44] = true;
        //        foreach (KeyValuePair<int, string> pair in inGameAchivement)
        //        {
        //            if (pair.Key == 44)
        //            {
        //                if (AchText1 == null)
        //                {
        //                    AchText1 = pair.Value;
        //                }
        //                else if (AchText2 == null)
        //                {
        //                    AchText2 = pair.Value;
        //                }
        //                else if (AchText3 == null)
        //                {
        //                    AchText3 = pair.Value;
        //                }
        //            }
        //        }
        //    }
        //}


        if (AchText2 == null)   // 1번에 저장된 클리어 업적 표시 
        {
            AchText2 = AchText3;
            AchText3 = null;
        }
        if (AchText1 == null)
        {
            AchText1 = AchText2;
            AchText2 = null;
        }
        if (AchText1 != null)
        {
            AchiveText1.text = AchText1;
            achiveStack++;
        }
        if (achiveStack >= 2) // 업적은 2초간 표시
        {
            AchiveText1.text = null;
            AchText1 = null;
            achiveStack = 0;
        }



        yield break;
    }
    IEnumerator CheckAchivement2()  // 전체 업적 클리어 확인하는 함수  스테이지 클리어시 한번만 확인
    {
        // total 값 갱신
        TotalAccumulDMG += ((int)player.tailDamage_Accumulated + (int)player.headDamage_Accumulated);
        if (TotalMaxDMG < (int)player.tailDamage_Maximum)
        {
            TotalMaxDMG = (int)player.tailDamage_Maximum;
        }
        if (TotalMaxDMG < (int)player.headDamage_Maximum)
        {
            TotalMaxDMG = (int)player.headDamage_Maximum;
        }
        TotalMonsterDeadCNT += MonsterDeadCNT;



        if (TotalAccumulDMG >= (int)Total_Achivement_AcummulDMG.AcummulDMG_num0)        // 총 누적데미지가 세팅값 이상시 
        {
            if (isTotalGameAchivement[0] != true && CheckisTotalGameAchivement[0] != true)
            {
                isTotalGameAchivement[0] = true;
                CheckisTotalGameAchivement[0] = true;
                //foreach (KeyValuePair<int, string> pair in totalAchivement)       // 전체 업적은 스테이지에서 일단 미표기로?
                //{
                //    if (pair.Key == 0)   // 0번 키(Key = 왼쪽 int 형)면
                //    {
                //        if (AchText1 == null)
                //        {
                //            AchText1 = pair.Value; // 0번 키에 해당하는 string 써줌(Value =오른쪽 string형)
                //        }
                //        else if (AchText2 == null)
                //        {
                //            AchText2 = pair.Value; // AchText1 이 화면에 표시중이면 2번에 저장
                //        }
                //        else if (AchText3 == null)
                //        {
                //            AchText3 = pair.Value;
                //        }
                //    }
                //}
            }
        }
        if (TotalAccumulDMG >= (int)Total_Achivement_AcummulDMG.AcummulDMG_num1)
        {
            if (isTotalGameAchivement[1] != true && CheckisTotalGameAchivement[1] != true)
            {
                isTotalGameAchivement[1] = true;
                CheckisTotalGameAchivement[1] = true;
            }
        }
        if (TotalAccumulDMG >= (int)Total_Achivement_AcummulDMG.AcummulDMG_num2)
        {
            if (isTotalGameAchivement[2] != true && CheckisTotalGameAchivement[2] != true)
            {
                isTotalGameAchivement[2] = true;
                CheckisTotalGameAchivement[2] = true;
            }
        }
        if (TotalAccumulDMG >= (int)Total_Achivement_AcummulDMG.AcummulDMG_num3)
        {
            if (isTotalGameAchivement[3] != true && CheckisTotalGameAchivement[3] != true)
            {
                isTotalGameAchivement[3] = true;
                CheckisTotalGameAchivement[3] = true;
            }
        }
        if (TotalAccumulDMG >= (int)Total_Achivement_AcummulDMG.AcummulDMG_num4)
        {
            if (isTotalGameAchivement[4] != true && CheckisTotalGameAchivement[4] != true)
            {
                isTotalGameAchivement[4] = true;
                CheckisTotalGameAchivement[4] = true;
            }
        }


        if (TotalMaxDMG >= (int)Total_Achivement_MaxDMG.TotalMaxDMG_num0)
        {
            if (isTotalGameAchivement[10] != true && CheckisTotalGameAchivement[10] != true)
            {
                isTotalGameAchivement[10] = true;
                CheckisTotalGameAchivement[10] = true;
            }
        }
        if (TotalMaxDMG >= (int)Total_Achivement_MaxDMG.TotalMaxDMG_num1)
        {
            if (isTotalGameAchivement[11] != true && CheckisTotalGameAchivement[11] != true)
            {
                isTotalGameAchivement[11] = true;
                CheckisTotalGameAchivement[11] = true;
            }
        }
        if (TotalMaxDMG >= (int)Total_Achivement_MaxDMG.TotalMaxDMG_num2)
        {
            if (isTotalGameAchivement[12] != true && CheckisTotalGameAchivement[12] != true)
            {
                isTotalGameAchivement[12] = true;
                CheckisTotalGameAchivement[12] = true;
            }
        }
        if (TotalMaxDMG >= (int)Total_Achivement_MaxDMG.TotalMaxDMG_num3)
        {
            if (isTotalGameAchivement[13] != true && CheckisTotalGameAchivement[13] != true)
            {
                isTotalGameAchivement[13] = true;
                CheckisTotalGameAchivement[13] = true;
            }
        }
        if (TotalMaxDMG >= (int)Total_Achivement_MaxDMG.TotalMaxDMG_num4)
        {
            if (isTotalGameAchivement[14] != true && CheckisTotalGameAchivement[14] != true)
            {
                isTotalGameAchivement[14] = true;
                CheckisTotalGameAchivement[14] = true;
            }
        }


        if (TotalMonsterDeadCNT >= (int)Total_Achivement_Kill.TotalKill_num0)
        {
            if (isTotalGameAchivement[20] != true && CheckisTotalGameAchivement[20] != true)
            {
                isTotalGameAchivement[20] = true;
                CheckisTotalGameAchivement[20] = true;
            }
        }
        if (TotalMonsterDeadCNT >= (int)Total_Achivement_Kill.TotalKill_num1)
        {
            if (isTotalGameAchivement[21] != true && CheckisTotalGameAchivement[21] != true)
            {
                isTotalGameAchivement[21] = true;
                CheckisTotalGameAchivement[21] = true;
            }
        }
        if (TotalMonsterDeadCNT >= (int)Total_Achivement_Kill.TotalKill_num2)
        {
            if (isTotalGameAchivement[22] != true && CheckisTotalGameAchivement[22] != true)
            {
                isTotalGameAchivement[22] = true;
                CheckisTotalGameAchivement[22] = true;
            }
        }
        if (TotalMonsterDeadCNT >= (int)Total_Achivement_Kill.TotalKill_num3)
        {
            if (isTotalGameAchivement[23] != true && CheckisTotalGameAchivement[23] != true)
            {
                isTotalGameAchivement[23] = true;
                CheckisTotalGameAchivement[23] = true;
            }
        }
        if (TotalMonsterDeadCNT >= (int)Total_Achivement_Kill.TotalKill_num4)
        {
            if (isTotalGameAchivement[24] != true && CheckisTotalGameAchivement[24] != true)
            {
                isTotalGameAchivement[24] = true;
                CheckisTotalGameAchivement[24] = true;
            }
        }



        yield break;
    }
    void Clear() // 초기화
    {
        MonsterDeadCNT = 0;
        TailGetCNT = 0;
        EliteMonsterDeadCNT = 0;
    }
    public void GameStatusSave() // 스테이터스 저장
    {
        PlayerPrefs.SetInt("Save_Cash_Candy", Total_Candy);
        PlayerPrefs.SetInt("Save_Cash_Cake", Total_Cake);
        PlayerPrefs.SetInt("Save_Cash_TotalAccumulDMG", TotalAccumulDMG);
        PlayerPrefs.SetInt("Save_Cash_TotalMaxDMG", TotalMaxDMG);
        PlayerPrefs.SetInt("Save_Cash_TotalMonsterDeadCNT", TotalMonsterDeadCNT);
        PlayerPrefs.SetInt("Save_RabbitUnlock", System.Convert.ToInt32(Tail_Scene0Control.RabbitUnlock));
        string str = "";
        string str2 = "";
        for (int i = 0; i < (int)AchiveNum.AchiveNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (CheckisTotalGameAchivement[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        for (int i = 0; i < (int)BonusNum.BonusNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (CheckisTotalGameBonus[i])  // 업적 true 일시, 1로 저장
            {
                str2 = str2 + "1" + ',';
            }
            else
            {
                str2 = str2 + "0" + ',';
            }
        }
        PlayerPrefs.SetString("Save_Cash_CheckisTotalGameAchivement", str);
        PlayerPrefs.SetString("Save_Cash_CheckisTotalGameBonus", str2);

        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }
    public void GameStatusLoad() // 스테이터스 로드
    {
        int cash_Candy = PlayerPrefs.GetInt("Save_Cash_Candy");
        int cash_Cake = PlayerPrefs.GetInt("Save_Cash_Cake");
        int cash_TotalAccumulDMG = PlayerPrefs.GetInt("Save_Cash_TotalAccumulDMG");
        int cash_TotalMaxDMG = PlayerPrefs.GetInt("Save_Cash_TotalMaxDMG");
        int cash_TotalMonsterDeadCNT = PlayerPrefs.GetInt("Save_Cash_TotalMonsterDeadCNT");
        string strarr = PlayerPrefs.GetString("Save_Cash_CheckisTotalGameAchivement");
        string strarr2 = PlayerPrefs.GetString("Save_Cash_CheckisTotalGameBonus");
        int rabbitUnlock = PlayerPrefs.GetInt("Save_RabbitUnlock");
        string[] str = new string[(int)AchiveNum.AchiveNum];
        str = strarr.Split(',');
        for (int i = 0; i < (int)AchiveNum.AchiveNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (str[i] == "" || str[i] == null)
            {
                break;
            }
            else if (str[i] == "0")
            {
                CheckisTotalGameAchivement[i] = false;
            }
            else if (str[i] == "1")
            {
                CheckisTotalGameAchivement[i] = true;
            }
        }
        string[] str2 = new string[(int)BonusNum.BonusNum];
        str2 = strarr2.Split(',');
        for (int i = 0; i < (int)BonusNum.BonusNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (str2[i] == "" || str2[i] == null)
            {
                break;
            }
            else if (str2[i] == "0")
            {
                CheckisTotalGameBonus[i] = false;
            }
            else if (str2[i] == "1")
            {
                CheckisTotalGameBonus[i] = true;
            }
        }
        Total_Candy = cash_Candy;
        Total_Cake = cash_Cake;
        TotalAccumulDMG = cash_TotalAccumulDMG;
        TotalMaxDMG = cash_TotalMaxDMG;
        TotalMonsterDeadCNT = cash_TotalMonsterDeadCNT;
        Tail_Scene0Control.RabbitUnlock = System.Convert.ToBoolean(rabbitUnlock);
    }
    IEnumerator BossDeadEffect()            //보스 죽었을때 카메라 이동 
    {
        enemyBoss = GameObject.FindGameObjectWithTag("EnemyBoss");
        player.camera.gameObject.SetActive(false);
        GameObject.FindGameObjectWithTag("SubCameraBox").transform.Find("SubCamera").gameObject.SetActive(true);
        subCamera = GameObject.FindGameObjectWithTag("SubCamera").GetComponent<Camera>();
        Vector3 targetPos = new Vector3(enemyBoss.transform.position.x, enemyBoss.transform.position.y, enemyBoss.transform.position.z - 1);    // 카메라 z축 0되면 겹쳐져서 화면 파랗게 변함
        Vector3 cameraPos = new Vector3(player.camera.transform.position.x, player.camera.transform.position.y, player.camera.transform.position.z);
        subCamera.transform.position = cameraPos;
        //Time.timeScale = 0.4f;
        //for(int i = 0; i<51; i++)
        //{
        //    player.camera.transform.position = Vector3.Lerp(cameraPos, targetPos, 0.7f+0.01f*i);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //yield return new WaitForSeconds(0.5f);
        //Time.timeScale = 1f;
        //player.camera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, player.transform.position.z -1);     
        //yield break;
        Time.timeScale = 0.4f;
        for (int i = 0; i < 51; i++)
        {
            subCamera.transform.position = Vector3.Lerp(cameraPos, targetPos, 0.7f + 0.01f * i);
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(1.5f);
        Time.timeScale = 1f;
        subCamera.gameObject.SetActive(false);
        player.camera.gameObject.SetActive(true);
        player.camera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, player.transform.position.z - 1);
        yield break;


    }
    public void TailChoiceButton1Click()
    {
        if (isCanClickButton)
        {
            isTailChoiceButton1Click = true;
            isCanClickButton = false;
        }
    }
    public void TailChoiceButton2Click()
    {
        if (isCanClickButton)
        {
            isTailChoiceButton2Click = true;
            isCanClickButton = false;
        }
    }
    public void TailChoiceButton3Click()
    {
        if (isCanClickButton)
        {
            isTailChoiceButton3Click = true;
            isCanClickButton = false;
        }
    }
    IEnumerator NowLoading() // 로딩 표시 
    {
        LoadingTipNum = Random.Range(0, 101);   // 로딩팁 번호 지정 (0~ 팁 갯수 만큼)
        SetLoadingTipText(LoadingTipNum % 5);
        isLoading = true;
        while (LoadingTime < 100)
        {
            LoadingTime++;
            yield return null;
        }
        isLoading = false;
        isLoadingEnd = true;

        yield break;
    }
    void SetLoadingTipText(int num)
    {
        switch (num)
        {
            case 0:
                LoadingTipText.text = "꼬리를 빠르게 회전시 더 강한 공격이 발생합니다.";
                break;
            case 1:
                LoadingTipText.text = "대시와 방향전환을 적절히 사용시 꼬리에 강한 원심력이 발생합니다.";
                break;
            case 2:
                LoadingTipText.text = "적이 발생하는 범위 공격은 꼬리에 피해를 입힙니다.";
                break;
            case 3:
                LoadingTipText.text = "치킨을 먹으면 기분이 좋아집니다.";
                break;
            case 4:
                LoadingTipText.text = "대쉬는 항상 사용하는 것보다 끊어서 사용하는 것이 좋습니다.";
                break;
            default:
                LoadingTipText.text = "사람은 실수에서 배웁니다. 하지만 그 실수가 내것일 필요는 없죠.";
                break;

        }
    }
    public void GetEnemyTail(Collider2D colldier)  // 떨어진 꼬리랑 충돌시
    {
        if (isGetEnemy == true)
        {
            GetEnemyImage.gameObject.SetActive(true);
            GetEnemyImage.sprite = colldier.GetComponent<Image>().sprite;
            GetEnemyText.text = "GET";
        }

    }
    public void GetEnemyTailOff()   // 떨어진 꼬리 범위 벗어났을시
    {

        GetEnemyImage.gameObject.SetActive(false);
        GetEnemyText.text = "";

    }
    public void GetEnemyButton()    // 꼬리 Get 버튼 눌렀을시 (UI 우측 가방)
    {
        if (isGetEnemy == true)
        {
            Collider2D colldier;
            player.GetEnemyTailOut(out colldier);
            for (int index = 0; index < EnemyBagItemNum; index++)
            {
                if (EnemyBagItem[index] == null)
                {
                    EnemyBagPanel.transform.GetChild(index).GetChild(0).GetComponent<Image>().sprite = colldier.GetComponent<Image>().sprite; // 판넬 0~9번까지 칸수 각각 칸수의 0번째가 이미지임
                    EnemyBagItem[index] = colldier.GetComponent<Tail_TailData>().tailName;
                   
                    //colldier.GetComponent<Tail_Tail>().isConnected = false;
                    //colldier.GetComponent<Tail_Tail>().springJoint.enabled = false;
                    //colldier.GetComponent<Tail_Tail>().springJoint.connectedBody = null;
                    //colldier.GetComponent<Tail_Tail>().head = null;
                    //colldier.GetComponent<Tail_Tail>().num = 1000;  // 떨어진상태 num 1000으로 설정
                    //colldier.GetComponent<Tail_Tail>().sleepMode = true;
                    //colldier.GetComponent<Tail_Tail>().despawnTime_clearTime = 0;

                    //colldier.GetComponent<Tail_Tail>().isConnected = false;    //연결끊고
                    //colldier.GetComponent<Tail_Tail>().springJoint.enabled = false; //스프링끊고
                    //colldier.GetComponent<Tail_Tail>().springJoint.connectedBody = null; //스프링끊고2
                    //colldier.GetComponent<Tail_Tail>().head = null;    // head 상태 초기화
                    //colldier.GetComponent<Tail_Tail>().num = 1000;  // 한번떨어지면 num 90으로 설정
                    //colldier.GetComponent<Tail_Tail>().despawnTime_clearTime = 0;

                    colldier.gameObject.SetActive(false);
                    break;
                }
            }
        }
    }
    public void GetEnemyBagButton() // 냉장고 에서 꼬리 획득버튼
    {
        int index = EventSystem.current.currentSelectedGameObject.transform.parent.GetSiblingIndex();
        //int index = EnemyBagPanel.transform.GetSiblingIndex();
        string name = EnemyBagItem[index];
        if(player.tailCount == player.tailMaxCount)
        {
            return;
        }
        if (name == null)
        {
            return;
        }
        GameObject tailCopy = ObjectManager.MakeObject(name);
        tailCopy.transform.position = player.transform.position;
        EnemyBagItem[index] = null;
        EnemyBagPanel.transform.GetChild(index).GetChild(0).GetComponent<Image>().sprite = MaskImage.GetComponent<Image>().sprite;
        tailCopy.GetComponent<Tail_Tail>().isMakedFromBag = true;
    }


    //public void OpenBagButton() // 냉장고 여는버튼  --> 항시 표시로 변경
    //{
    //    if (EnemyBagPanel.activeSelf == false)
    //    {
    //        EnemyBagPanel.SetActive(true);
    //    }
    //    else
    //    {
    //        EnemyBagPanel.SetActive(false);
    //    }
    //}
}

