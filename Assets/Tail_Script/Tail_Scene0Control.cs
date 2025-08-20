using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Tail_Scene0Control : MonoBehaviour         // Scene0Control 만 특별하게 관리, SceneControl 과 쓰임이 많이 다름
{
    [HideInInspector] Tail_DataBox DataBox;

    public bool isDeveloperMode;            // Developer 모드인지 확인, True 이면 모든 기능 해금  -> Inspector에서 설정가능
    public static bool isGameFirstStart;  // 게임 처음 시작인지 확인 처음아니면 처음 켜지는 MOLMOL 화면 스킵
    public GameObject panel1;   // 원들어있는 판넬
    public GameObject panel2;   // 시작시 molmol 나오는 판넬
    public GameObject panel3;
    public GameObject panel4;
    public GameObject panel5;   // 원
    public GameObject panel6;   // 원 텍스트 - TailProject
    public GameObject panel7;
    public GameObject panel8;
    public GameObject panel9;
    public GameObject Button7;  // stage button
    public GameObject Button8;  // upgrade button
    public GameObject Button9;  // setting button
    public GameObject panel7_2;
    public GameObject panel7_3;   // stage 선택 가능한 창
    public GameObject panel8_2;
    public GameObject StorePanel;     // 특성 확인 가능한 창
    public GameObject panel9_2;
    public GameObject SettingPanel;
    public GameObject MotherShipPanel;
    public GameObject StoreContent; // 스토어에서 구입 목록이 있는 각각의 칸들 전체포함 판넬
    public GameObject StartMainMenuTotalPanel; // 메뉴 on off 관리 할 panel
    public GameObject StartMainMenuPanel_A; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳   //tutorial
    public GameObject StartMainMenuPanel_A2; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳  //mothership
    public GameObject StartMainMenuPanel_B; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject StartMainMenuPanel_C; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject StartMainMenuPanel_D; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject StartMainMenuPanelBackGround; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject BlankPanel_A; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject BlankPanel_B; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject BlankPanel_C; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject BlankPanel_D; // 시작시 돌아가는 메인메뉴 텍스트 표시할곳
    public GameObject CircleDarkPanel; // 시작시 원 모양 검게
    public GameObject CircleLinePanel; // 시작시 원 모양 검게
    public GameObject UpButton; // 버튼관리용
    public GameObject DownButton; // 버튼관리용
    public GameObject StageSelectPanel;
    public GameObject Stage1NoticePanel;
    public GameObject Stage2NoticePanel;
    public GameObject Stage3NoticePanel;
    public GameObject MessageBoxPanel;
    public GameObject DeveloperNamePanel;
    public GameObject PlayerStatBoxCowPanel;
    public GameObject PlayerStatBoxRabbitPanel;
    public GameObject PlayerStatBoxPanel;
    public GameObject TogglePanel;
    public GameObject MenuToggleOpenPanel;
    public GameObject MenuTogglePanel;
    public GameObject PlayerSelectDisplayPanel;
    public GameObject CowImagePanel;
    public GameObject RabbitImagePanel;
    public GameObject PigImagePanel;
    public GameObject CatImagePanel;

    int rotateCount; // rotate 관리할 값
    int stageID;    // 현재 클릭된 StageID
    int playerID;    // 현재 클릭된 StageID
    public static int StageNumer;    // 현재 클릭된 StageID

    public Text tx;
    public Text TotalCandyText;
    public Text TotalCakeText;
    public Text PlayerStatAtkText;
    public Text PlayerStatHpText;
    public Text PlayerAbilityPointText;
    public Text DeveloperNameText;
    public GameObject PlayerSkillImage;
    private string m_text = "MOLMOL GAME";
    RectTransform panel5Pos;
    RectTransform panel6Pos;
    RectTransform CircleDarkPanelPos;
    RectTransform panel7Pos;    // stage panel
    RectTransform panel7_2Pos;
    RectTransform panel8Pos;    // upgrade panel
    RectTransform panel8_2Pos;
    RectTransform panel9Pos;
    RectTransform panel9_2Pos;
    RectTransform BlankPanel_A_Pos;    // Panel Pos 기억용도
    RectTransform BlankPanel_B_Pos;
    RectTransform BlankPanel_C_Pos;
    RectTransform BlankPanel_D_Pos;

    Vector2 panel7PosSave; // 메뉴 버튼 위치값 저장용
    Vector2 panel7_2PosSave;
    Vector2 panel8PosSave;
    Vector2 panel8_2PosSave;
    Vector2 panel9PosSave;
    Vector2 panel9_2PosSave;

    // 재화 

    public int Cash_Candy;
    public int Cash_Cake;
    int price_Candy;
    int price_Cake;
    int AbilityPoint;


    // 기기에 저장할 값들

    public int Cash_TotalAccumulDMG;     // 게임전체 누적데미지 , 차후 long형으로 누적량 커질거 대비
    public int Cash_TotalMaxDMG;          // 게임전체 Max데미지
    public int Cash_TotalMonsterDeadCNT;  // 게임전체 몬스터죽은 횟수


    public bool GameStartFirstTime; //게임 완전 처음 실행시 init 위해


    // etc    static 포함
    string stringBonus; // 저장용값
    static public int PlayerDamage_MasterOption; // 플레이시 플레이어 데미지 변경가능하게 마스터옵션으로?
    public TMP_InputField playerDamageInputField;
    static public Vector2 PlayerStartPosition;  // 플레이어 맵이동시 Position
    static public bool ClearTutorial;  // Tutorial 클리어했는지 여부 1회 clear 판단
    static public bool FirstOpenGame;  // 첫번째 실행때만 초기로그 뜨게
    static public int PlayerSelectNum;  // 어떤캐릭터로 선택했는지 -> 1 Cow 2 Pig 3 Cat 4 Rabbit; 
    static public bool RabbitUnlock;  // 해금관련
    static public bool CatUnlock;  // 해금관련
    static public bool PigUnlock;  // 해금관련
    static public int PlayerCowStatAtkUpgradeCount;
    static public int PlayerCowStatHpUpgradeCount;
    static public int PlayerRabbitStatAtkUpgradeCount;
    static public int PlayerRabbitStatHpUpgradeCount;


    // Audio
    [HideInInspector] public Tail_AudioController audioController;
    [HideInInspector] public Tail_BackGroundMusic backGroundAudioController;

    // Camera
    [HideInInspector] public Camera camera;
    //MainStep 
    int MainStep = 0;
    enum MainMenuStep   // 메인 메뉴 관리 목적
    {
        DefaultMenu = 10,    // 게임Start 이후 초기 메뉴 집합 화면
        TutorialMenu = 100,
        StageMenu = 200, StageMenuSelect,
        StoreMenu = 300,
        SettingMenu = 400,
        MotherShipMenu = 500, MotherShipPlayerSelect,
        DeveloperNameMenu = 600
    }
    private void Awake()
    {
        Application.targetFrameRate = 60; // 프레임 고정

    }
    private void Start()
    {
        DataBox = Tail_DataBox.GetInstance_DataManager();

        panel5Pos = panel5.GetComponent<RectTransform>();
        CircleDarkPanelPos = CircleDarkPanel.GetComponent<RectTransform>();
        panel6Pos = panel6.GetComponent<RectTransform>();
        panel7Pos = panel7.GetComponent<RectTransform>();
        panel8Pos = panel8.GetComponent<RectTransform>();
        panel9Pos = panel9.GetComponent<RectTransform>();
        panel7_2Pos = panel7_2.GetComponent<RectTransform>();
        panel8_2Pos = panel8_2.GetComponent<RectTransform>();
        panel9_2Pos = panel9_2.GetComponent<RectTransform>();

        //if (isGameFirstStart == false)
        //{
        //    StartCoroutine(_typing());
        //    isGameFirstStart = true;
        //    GameStatusLoad();
        //    StoreBonusEffectOn();
        //}
        //else
        //{
        //    LoadStatus();
        //    //GameStatusSave();  // gamemanager 에서 클리어시 저장함
        //    panel1.SetActive(true);
        //    panel2.SetActive(false);
        //    panel3.SetActive(true);
        //    panel4.SetActive(true);
        //}

        int GameStartNotFirstTime = PlayerPrefs.GetInt("Save_GameStartNotFirstTime");

        GameStartFirstTime = !Convert.ToBoolean(GameStartNotFirstTime);

        if (GameStartFirstTime) // 게임 완전 처음 시작시 값설정후 저장
        {
            GameStartFirstTime = false;
            GameStatusInitSave();
        }

        if (FirstOpenGame == false)
        {
            FirstOpenGame = true;
            StartCoroutine(_typing());
            isGameFirstStart = true;
            GameStatusLoad();
            StoreBonusEffectOn();
        }
        else
        {
            panel1.SetActive(true);
            panel2.SetActive(false);
            panel3.SetActive(true);
            panel4.SetActive(true);
            FirstOpenGame = true;
            GameStatusLoad();
            StoreBonusEffectOn();
        }

        PlayerDamage_MasterOption = 0;

        GameObject audio = GameObject.Find("AudioController");
        audioController = audio.GetComponent<Tail_AudioController>();
        GameObject backGroundAudio = GameObject.Find("BackGroundAudioController");
        backGroundAudioController = backGroundAudio.GetComponent<Tail_BackGroundMusic>();
        GameObject cam = GameObject.Find("Camera");
        camera = cam.GetComponent<Camera>();

        if (ClearTutorial)
        {
            StartMainMenuPanel_A.SetActive(false);
            StartMainMenuPanel_A2.SetActive(true);
        }
        else
        {
            StartMainMenuPanel_A.SetActive(true);
            StartMainMenuPanel_A2.SetActive(false);
        }
    }
    IEnumerator _typing()
    {
        yield return new WaitForSeconds(1.2f);
        audioController.PlaySound("TYPING");
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < m_text.Length; i++)
        {
            tx.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.07f);
        }
        yield return new WaitForSeconds(0.5f);
        tx.text = "";
        yield return new WaitForSeconds(0.2f);
        tx.text = m_text;
        yield return new WaitForSeconds(0.2f);
        tx.text = "";
        yield return new WaitForSeconds(0.2f);
        tx.text = m_text;
        yield return new WaitForSeconds(0.2f);
        panel1.SetActive(true);
        panel2.SetActive(false);
        panel3.SetActive(true);
        panel4.SetActive(true);

        yield break;
    }

    public void StartButtonClick()
    {
        audioController.PlaySound("STARTGAME");
        panel3.SetActive(false);
        panel4.SetActive(false);
        CircleDarkPanel.SetActive(true);
        //panel5.SetActive(false);
        panel6.SetActive(false);
        if (ClearTutorial)
        {
            StartCoroutine(CircleMoveNew());
        }
        else
        {
            StartCoroutine(CircleMoveFirstStart());
        }
        //StartMainMenuNew();
        //StartCoroutine(CircleMove());
        //StartCoroutine(StartMenuMove());
        backGroundAudioController.PlaySound("MAIN1");
    }

    public void StartMainMenuNew()
    {
        MainStep = (int)MainMenuStep.StoreMenu;
        StartMainMenuTotalPanel.SetActive(true);
        rotateCount = 0;
        BlankPanel_A = StartMainMenuPanel_A;
        BlankPanel_B = StartMainMenuPanel_B;
        BlankPanel_C = StartMainMenuPanel_C;
        BlankPanel_D = StartMainMenuPanel_D;
        //Color colorMenu_A = StartMainMenuPanel_A.GetComponent<Image>().color;
        //Color colorMenu_B = StartMainMenuPanel_B.GetComponent<Image>().color;
        //Color colorMenu_C = StartMainMenuPanel_C.GetComponent<Image>().color;
        //Color colorMenu_D = StartMainMenuPanel_D.GetComponent<Image>().color;
        //Color colorB = StartMainMenuPanelBackGround.GetComponent<Image>().color;
        //Color colorC = StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color;
        //StartMainMenuPanel_A.GetComponent<Image>().color = new Color(colorMenu_A.r, colorMenu_A.g, colorMenu_A.b, 0);
        //StartMainMenuPanel_B.GetComponent<Image>().color = new Color(colorMenu_B.r, colorMenu_B.g, colorMenu_B.b, 0);
        //StartMainMenuPanel_C.GetComponent<Image>().color = new Color(colorMenu_C.r, colorMenu_C.g, colorMenu_C.b, 0);
        //StartMainMenuPanel_D.GetComponent<Image>().color = new Color(colorMenu_D.r, colorMenu_D.g, colorMenu_D.b, 0);
        //StartMainMenuPanelBackGround.GetComponent<Image>().color = new Color(colorB.r, colorB.g, colorB.b, 0);
        //StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(colorC.r, colorC.g, colorC.b, 0);
        StartCoroutine(MenuLightOn());
        StartCoroutine(MenuOnOffControl());
    }
    IEnumerator MenuLightOn()    // 메뉴 어둡다가 밝아지도록 하는
    {
        UpButton.SetActive(true);
        DownButton.SetActive(true);

        float aValue = 0;
        for (int i = 0; i < 70; i++)
        {
            aValue++;
            StartMainMenuPanel_A.GetComponent<Image>().color = new Color(StartMainMenuPanel_A.GetComponent<Image>().color.r,
StartMainMenuPanel_A.GetComponent<Image>().color.g, StartMainMenuPanel_A.GetComponent<Image>().color.b, aValue * 0.01f);
            StartMainMenuPanel_B.GetComponent<Image>().color = new Color(StartMainMenuPanel_B.GetComponent<Image>().color.r,
StartMainMenuPanel_B.GetComponent<Image>().color.g, StartMainMenuPanel_B.GetComponent<Image>().color.b, aValue * 0.01f);
            StartMainMenuPanel_C.GetComponent<Image>().color = new Color(StartMainMenuPanel_C.GetComponent<Image>().color.r,
StartMainMenuPanel_C.GetComponent<Image>().color.g, StartMainMenuPanel_C.GetComponent<Image>().color.b, aValue * 0.01f);
            StartMainMenuPanel_D.GetComponent<Image>().color = new Color(StartMainMenuPanel_D.GetComponent<Image>().color.r,
StartMainMenuPanel_D.GetComponent<Image>().color.g, StartMainMenuPanel_D.GetComponent<Image>().color.b, aValue * 0.01f);


            StartMainMenuPanelBackGround.GetComponent<Image>().color = new Color(StartMainMenuPanelBackGround.GetComponent<Image>().color.r,
                StartMainMenuPanelBackGround.GetComponent<Image>().color.g, StartMainMenuPanelBackGround.GetComponent<Image>().color.b, aValue * 0.01f);


            StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color.r,
StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color.g, StartMainMenuPanel_A.transform.GetChild(0).GetComponent<Text>().color.b, aValue * 0.02f);
            StartMainMenuPanel_B.transform.GetChild(0).GetComponent<Text>().color = new Color(StartMainMenuPanel_B.transform.GetChild(0).GetComponent<Text>().color.r,
StartMainMenuPanel_B.transform.GetChild(0).GetComponent<Text>().color.g, StartMainMenuPanel_B.transform.GetChild(0).GetComponent<Text>().color.b, aValue * 0.01f);
            StartMainMenuPanel_C.transform.GetChild(0).GetComponent<Text>().color = new Color(StartMainMenuPanel_C.transform.GetChild(0).GetComponent<Text>().color.r,
StartMainMenuPanel_C.transform.GetChild(0).GetComponent<Text>().color.g, StartMainMenuPanel_C.transform.GetChild(0).GetComponent<Text>().color.b, aValue * 0.01f);
            StartMainMenuPanel_D.transform.GetChild(0).GetComponent<Text>().color = new Color(StartMainMenuPanel_D.transform.GetChild(0).GetComponent<Text>().color.r,
StartMainMenuPanel_D.transform.GetChild(0).GetComponent<Text>().color.g, StartMainMenuPanel_D.transform.GetChild(0).GetComponent<Text>().color.b, aValue * 0.01f);

            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(0.3f);

        yield break;

    }
    IEnumerator MenuOnOffControl()      // 튜토리얼 클리어에 따라 메뉴 on off
    {
        if (!ClearTutorial)
        {
            TogglePanel.SetActive(false);
        }
        yield return new WaitForSeconds(0.3f);

        yield break;
    }

    public void RotateUp()  // 위로 회전
    {
        if (rotateCount < 3)
        {
            rotateCount++;
        }
        else
        {
            rotateCount = 0;
        }
        UpButton.SetActive(false);
        DownButton.SetActive(false);
        RotateControl();
        StartCoroutine(RotateUpStart());
        StopCoroutine(RotateUpStart());
        ScaleColorControl();
        audioController.PlaySound("MAINUIMOVE");
    }

    public void RotateDown() // 아래로 회전
    {
        if (rotateCount > 0)
        {
            rotateCount--;
        }
        else
        {
            rotateCount = 3;
        }
        UpButton.SetActive(false);
        DownButton.SetActive(false);
        RotateControl();
        StartCoroutine(RotateDownStart());
        StopCoroutine(RotateDownStart());
        ScaleColorControl();
        audioController.PlaySound("MAINUIMOVE");

    }
    public void RotateControl()
    {
        switch (rotateCount)
        {
            case 0:
                if (!ClearTutorial)
                {
                    BlankPanel_A = StartMainMenuPanel_A;
                }
                else
                {
                    BlankPanel_A = StartMainMenuPanel_A2;
                }
                BlankPanel_B = StartMainMenuPanel_B;
                BlankPanel_C = StartMainMenuPanel_C;
                BlankPanel_D = StartMainMenuPanel_D;
                break;

            case 1:
                BlankPanel_A = StartMainMenuPanel_B;
                BlankPanel_B = StartMainMenuPanel_C;
                BlankPanel_C = StartMainMenuPanel_D;
                if (!ClearTutorial)
                {
                    BlankPanel_D = StartMainMenuPanel_A;
                }
                else
                {
                    BlankPanel_D = StartMainMenuPanel_A2;
                }
                break;

            case 2:
                BlankPanel_A = StartMainMenuPanel_C;
                BlankPanel_B = StartMainMenuPanel_D;
                if (!ClearTutorial)
                {
                    BlankPanel_C = StartMainMenuPanel_A;
                }
                else
                {
                    BlankPanel_C = StartMainMenuPanel_A2;
                }
                BlankPanel_D = StartMainMenuPanel_B;
                break;

            case 3:
                BlankPanel_A = StartMainMenuPanel_D;
                if (!ClearTutorial)
                {
                    BlankPanel_B = StartMainMenuPanel_A;
                }
                else
                {
                    BlankPanel_B = StartMainMenuPanel_A2;
                }
                BlankPanel_C = StartMainMenuPanel_B;
                BlankPanel_D = StartMainMenuPanel_C;
                break;


        }
    }
    IEnumerator RotateUpStart()
    {
        BlankPanel_A_Pos = BlankPanel_A.GetComponent<RectTransform>();
        BlankPanel_B_Pos = BlankPanel_B.GetComponent<RectTransform>();
        BlankPanel_C_Pos = BlankPanel_C.GetComponent<RectTransform>();
        BlankPanel_D_Pos = BlankPanel_D.GetComponent<RectTransform>();

        Vector2 vecA = BlankPanel_A_Pos.anchoredPosition;
        Vector2 vecB = BlankPanel_B_Pos.anchoredPosition;
        Vector2 vecC = BlankPanel_C_Pos.anchoredPosition;
        Vector2 vecD = BlankPanel_D_Pos.anchoredPosition;

        for (int i = 1; i < 22; i++)
        {
            if (i < 20)
            {
                BlankPanel_A_Pos.anchoredPosition = new Vector2(vecB.x - (vecB.x - vecA.x) / i, vecB.y - (vecB.y - vecA.y) / i);
                BlankPanel_B_Pos.anchoredPosition = new Vector2(vecC.x - (vecC.x - vecB.x) / i, vecC.y - (vecC.y - vecB.y) / i);
                BlankPanel_C_Pos.anchoredPosition = new Vector2(vecD.x - (vecD.x - vecC.x) / i, vecD.y - (vecD.y - vecC.y) / i);
                BlankPanel_D_Pos.anchoredPosition = new Vector2(vecA.x - (vecA.x - vecD.x) / i, vecA.y - (vecA.y - vecD.y) / i);

                yield return new WaitForSeconds(0.01f);
            }
            else if (i == 21)
            {
                BlankPanel_A_Pos.anchoredPosition = new Vector2(vecB.x, vecB.y);
                BlankPanel_B_Pos.anchoredPosition = new Vector2(vecC.x, vecC.y);
                BlankPanel_C_Pos.anchoredPosition = new Vector2(vecD.x, vecD.y);
                BlankPanel_D_Pos.anchoredPosition = new Vector2(vecA.x, vecA.y);
            }
        }

        UpButton.SetActive(true);
        DownButton.SetActive(true);

        yield break;
    }
    IEnumerator RotateDownStart()
    {
        BlankPanel_A_Pos = BlankPanel_A.GetComponent<RectTransform>();
        BlankPanel_B_Pos = BlankPanel_B.GetComponent<RectTransform>();
        BlankPanel_C_Pos = BlankPanel_C.GetComponent<RectTransform>();
        BlankPanel_D_Pos = BlankPanel_D.GetComponent<RectTransform>();
        Vector2 vecA = BlankPanel_A_Pos.anchoredPosition;
        Vector2 vecB = BlankPanel_B_Pos.anchoredPosition;
        Vector2 vecC = BlankPanel_C_Pos.anchoredPosition;
        Vector2 vecD = BlankPanel_D_Pos.anchoredPosition;

        for (int i = 1; i < 22; i++)
        {
            if (i < 20)
            {
                BlankPanel_A_Pos.anchoredPosition = new Vector2(vecD.x - (vecD.x - vecA.x) / i, vecD.y - (vecD.y - vecA.y) / i);
                BlankPanel_B_Pos.anchoredPosition = new Vector2(vecA.x - (vecA.x - vecB.x) / i, vecA.y - (vecA.y - vecB.y) / i);
                BlankPanel_C_Pos.anchoredPosition = new Vector2(vecB.x - (vecB.x - vecC.x) / i, vecB.y - (vecB.y - vecC.y) / i);
                BlankPanel_D_Pos.anchoredPosition = new Vector2(vecC.x - (vecC.x - vecD.x) / i, vecC.y - (vecC.y - vecD.y) / i);

                yield return new WaitForSeconds(0.01f);
            }
            else if (i == 21)
            {
                BlankPanel_A_Pos.anchoredPosition = new Vector2(vecD.x, vecD.y);
                BlankPanel_B_Pos.anchoredPosition = new Vector2(vecA.x, vecA.y);
                BlankPanel_C_Pos.anchoredPosition = new Vector2(vecB.x, vecB.y);
                BlankPanel_D_Pos.anchoredPosition = new Vector2(vecC.x, vecC.y);
            }
        }

        UpButton.SetActive(true);
        DownButton.SetActive(true);

        yield break;
    }
    public void ScaleColorControl()
    {
        switch (rotateCount)
        {
            case 0:
                BlankPanel_A.GetComponent<Image>().color = new Color(BlankPanel_A.GetComponent<Image>().color.r,
BlankPanel_A.GetComponent<Image>().color.g, BlankPanel_A.GetComponent<Image>().color.b, 0.8f);
                BlankPanel_B.GetComponent<Image>().color = new Color(BlankPanel_B.GetComponent<Image>().color.r,
BlankPanel_B.GetComponent<Image>().color.g, BlankPanel_B.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_C.GetComponent<Image>().color = new Color(BlankPanel_C.GetComponent<Image>().color.r,
BlankPanel_C.GetComponent<Image>().color.g, BlankPanel_C.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_D.GetComponent<Image>().color = new Color(BlankPanel_D.GetComponent<Image>().color.r,
BlankPanel_D.GetComponent<Image>().color.g, BlankPanel_D.GetComponent<Image>().color.b, 0.3f);

                BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.b, 1);
                BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_A_Pos.sizeDelta = new Vector2(1000, 250);
                BlankPanel_B_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_C_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_D_Pos.sizeDelta = new Vector2(400, 100);
                break;

            case 1:
                BlankPanel_A.GetComponent<Image>().color = new Color(BlankPanel_A.GetComponent<Image>().color.r,
BlankPanel_A.GetComponent<Image>().color.g, BlankPanel_A.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_B.GetComponent<Image>().color = new Color(BlankPanel_B.GetComponent<Image>().color.r,
BlankPanel_B.GetComponent<Image>().color.g, BlankPanel_B.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_C.GetComponent<Image>().color = new Color(BlankPanel_C.GetComponent<Image>().color.r,
BlankPanel_C.GetComponent<Image>().color.g, BlankPanel_C.GetComponent<Image>().color.b, 0.8f);
                BlankPanel_D.GetComponent<Image>().color = new Color(BlankPanel_D.GetComponent<Image>().color.r,
 BlankPanel_D.GetComponent<Image>().color.g, BlankPanel_D.GetComponent<Image>().color.b, 0.3f);

                BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.b, 1);
                BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_A_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_B_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_C_Pos.sizeDelta = new Vector2(1000, 250);
                BlankPanel_D_Pos.sizeDelta = new Vector2(400, 100);
                break;

            case 2:
                BlankPanel_A.GetComponent<Image>().color = new Color(BlankPanel_A.GetComponent<Image>().color.r,
BlankPanel_A.GetComponent<Image>().color.g, BlankPanel_A.GetComponent<Image>().color.b, 0.8f);
                BlankPanel_B.GetComponent<Image>().color = new Color(BlankPanel_B.GetComponent<Image>().color.r,
BlankPanel_B.GetComponent<Image>().color.g, BlankPanel_B.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_C.GetComponent<Image>().color = new Color(BlankPanel_C.GetComponent<Image>().color.r,
 BlankPanel_C.GetComponent<Image>().color.g, BlankPanel_C.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_D.GetComponent<Image>().color = new Color(BlankPanel_D.GetComponent<Image>().color.r,
BlankPanel_D.GetComponent<Image>().color.g, BlankPanel_D.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.b, 1);
                BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_A_Pos.sizeDelta = new Vector2(1000, 250);
                BlankPanel_B_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_C_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_D_Pos.sizeDelta = new Vector2(400, 100);
                break;

            case 3:
                BlankPanel_A.GetComponent<Image>().color = new Color(BlankPanel_A.GetComponent<Image>().color.r,
 BlankPanel_A.GetComponent<Image>().color.g, BlankPanel_A.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_B.GetComponent<Image>().color = new Color(BlankPanel_B.GetComponent<Image>().color.r,
BlankPanel_B.GetComponent<Image>().color.g, BlankPanel_B.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_C.GetComponent<Image>().color = new Color(BlankPanel_C.GetComponent<Image>().color.r,
 BlankPanel_C.GetComponent<Image>().color.g, BlankPanel_C.GetComponent<Image>().color.b, 0.8f);
                BlankPanel_D.GetComponent<Image>().color = new Color(BlankPanel_D.GetComponent<Image>().color.r,
 BlankPanel_D.GetComponent<Image>().color.g, BlankPanel_D.GetComponent<Image>().color.b, 0.3f);
                BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_A.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_B.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_C.transform.GetChild(0).GetComponent<Text>().color.b, 1);
                BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color = new Color(BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.r,
BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.g, BlankPanel_D.transform.GetChild(0).GetComponent<Text>().color.b, 0.5f);
                BlankPanel_A_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_B_Pos.sizeDelta = new Vector2(400, 100);
                BlankPanel_C_Pos.sizeDelta = new Vector2(1000, 250);
                BlankPanel_D_Pos.sizeDelta = new Vector2(400, 100);
                break;
        }

    }
    public void TutorialButtonClick()
    {
        MessageBoxPanel.SetActive(true);
        //MainStep = (int)MainMenuStep.StageMenu;
        //StartCoroutine(StageMenuMove());
        audioController.PlaySound("MAINUICLICK");
    }
    public void StageButtonClick()
    {
        MainStep = (int)MainMenuStep.StageMenu;
        StartCoroutine(StageMenuMove());
        audioController.PlaySound("MAINUICLICK");
    }
    public void BackMenuButtonClick()
    {
        audioController.PlaySound("BACKBUTTON");
        StartCoroutine(BackButtonClick());
        // StartCoroutine(StartMenuSetting());
    }

    public void UpgradeButtonClick()
    {
        MainStep = (int)MainMenuStep.StoreMenu;
        StartCoroutine(UpgradeMenuMove());
        StoreLoad();
        audioController.PlaySound("MAINUICLICK");
    }

    public void SettingButtonClick()
    {
        MainStep = (int)MainMenuStep.SettingMenu;
        StartCoroutine(SettingMenuMove());
        audioController.PlaySound("MAINUICLICK");
    }
    public void MotherShipButtonClick()
    {
        MainStep = (int)MainMenuStep.MotherShipMenu;
        StartCoroutine(MotherShipMenuMove());
        audioController.PlaySound("MAINUICLICK");
    }
    public void GameStatusInitSave() // 모든 스테이터스 저장
    {
        PlayerPrefs.SetInt("Save_Cash_Candy", 0);
        PlayerPrefs.SetInt("Save_Cash_Cake", 0);
        PlayerPrefs.SetInt("Save_Cash_TotalAccumulDMG", 0);
        PlayerPrefs.SetInt("Save_Cash_TotalMaxDMG", 0);
        PlayerPrefs.SetInt("Save_Cash_TotalMonsterDeadCNT", 0);
        PlayerPrefs.SetInt("Save_ClearTutorial", Convert.ToInt32(0));
        PlayerPrefs.SetInt("Save_RabbitUnlock", Convert.ToInt32(0));
        PlayerPrefs.SetInt("Save_AtkUpgradeCount", Convert.ToInt32(0));
        PlayerPrefs.SetInt("Save_HpkUpgradeCount", Convert.ToInt32(0));
        PlayerPrefs.SetInt("Save_AbilityPoint", Convert.ToInt32(5));
        PlayerPrefs.SetInt("Save_GameStartNotFirstTime", Convert.ToInt32(1));
        string str = "";
        for (int i = 0; i < (int)AchiveNum.AchiveNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (Tail_GameManager.CheckisTotalGameAchivement[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        str = "";
        for (int i = 0; i < (int)(int)BonusNum.BonusNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (Tail_GameManager.CheckisTotalGameBonus[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        PlayerPrefs.SetString("Save_Cash_CheckisTotalGameAchivement", str);

        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }
    public void GameStatusSave() // 모든 스테이터스 저장
    {
        PlayerPrefs.SetInt("Save_Cash_Candy", Cash_Candy);
        PlayerPrefs.SetInt("Save_Cash_Cake", Cash_Cake);
        PlayerPrefs.SetInt("Save_Cash_TotalAccumulDMG", Cash_TotalAccumulDMG);
        PlayerPrefs.SetInt("Save_Cash_TotalMaxDMG", Cash_TotalMaxDMG);
        PlayerPrefs.SetInt("Save_Cash_TotalMonsterDeadCNT", Cash_TotalMonsterDeadCNT);
        PlayerPrefs.SetInt("Save_ClearTutorial", Convert.ToInt32(ClearTutorial));
        PlayerPrefs.SetInt("Save_RabbitUnlock", Convert.ToInt32(RabbitUnlock));
        PlayerPrefs.SetInt("Save_CowAtkUpgradeCount", PlayerCowStatAtkUpgradeCount);
        PlayerPrefs.SetInt("Save_CowHpkUpgradeCount", PlayerCowStatHpUpgradeCount);
        PlayerPrefs.SetInt("Save_RabbitAtkkUpgradeCount", PlayerRabbitStatAtkUpgradeCount);
        PlayerPrefs.SetInt("Save_RabbitHpkUpgradeCount", PlayerRabbitStatHpUpgradeCount);
        PlayerPrefs.SetInt("Save_AbilityPoint", AbilityPoint);
        string str = "";
        for (int i = 0; i < (int)AchiveNum.AchiveNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (Tail_GameManager.CheckisTotalGameAchivement[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        str = "";
        for (int i = 0; i < (int)(int)BonusNum.BonusNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (Tail_GameManager.CheckisTotalGameBonus[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        PlayerPrefs.SetString("Save_Cash_CheckisTotalGameAchivement", str);

        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }
    public void StoreStatusSave() // 상점에서 구입시스테이터스 저장
    {
        PlayerPrefs.SetInt("Save_Cash_Candy", Cash_Candy);
        PlayerPrefs.SetInt("Save_Cash_Cake", Cash_Cake);
        string str = "";
        for (int i = 0; i < (int)(int)BonusNum.BonusNum; i++)   // 저장하기위해 배열을 string으로 바꿈
        {
            if (Tail_GameManager.CheckisTotalGameBonus[i])  // 업적 true 일시, 1로 저장
            {
                str = str + "1" + ',';
            }
            else
            {
                str = str + "0" + ',';
            }
        }
        PlayerPrefs.SetString("Save_Cash_CheckisTotalGameBonus", str);
        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }
    public void GameStatusLoad() // 모든 스테이터스 로드
    {
        int cash_Candy = PlayerPrefs.GetInt("Save_Cash_Candy");
        int cash_Cake = PlayerPrefs.GetInt("Save_Cash_Cake");
        int cash_TotalAccumulDMG = PlayerPrefs.GetInt("Save_Cash_TotalAccumulDMG");
        int cash_TotalMaxDMG = PlayerPrefs.GetInt("Save_Cash_TotalMaxDMG");
        int cash_TotalMonsterDeadCNT = PlayerPrefs.GetInt("Save_Cash_TotalMonsterDeadCNT");
        string strarr = PlayerPrefs.GetString("Save_Cash_CheckisTotalGameAchivement");
        string strarr2 = PlayerPrefs.GetString("Save_Cash_CheckisTotalGameBonus");
        int clearTutorial = PlayerPrefs.GetInt("Save_ClearTutorial");
        int rabbitUnlock = PlayerPrefs.GetInt("Save_RabbitUnlock");
        int cowAtkUpgradeCount = PlayerPrefs.GetInt("Save_CowAtkUpgradeCount");
        int cowHpUpgradeCount = PlayerPrefs.GetInt("Save_CowHpUpgradeCount");
        int rabbitAtkUpgradeCount = PlayerPrefs.GetInt("Save_RabbitAtkUpgradeCount");
        int rabbitHpUpgradeCount = PlayerPrefs.GetInt("Save_RabbitHpUpgradeCount");
        int abilityPoint = PlayerPrefs.GetInt("Save_AbilityPoint");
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
                Tail_GameManager.CheckisTotalGameAchivement[i] = false;
            }
            else if (str[i] == "1")
            {
                Tail_GameManager.CheckisTotalGameAchivement[i] = true;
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
                Tail_GameManager.CheckisTotalGameBonus[i] = false;
            }
            else if (str2[i] == "1")
            {
                Tail_GameManager.CheckisTotalGameBonus[i] = true;
            }
        }

        Cash_Candy = cash_Candy;
        Cash_Cake = cash_Cake;
        Cash_TotalAccumulDMG = cash_TotalAccumulDMG;
        Cash_TotalMaxDMG = cash_TotalMaxDMG;
        Cash_TotalMonsterDeadCNT = cash_TotalMonsterDeadCNT;

        Tail_GameManager.Total_Candy = Cash_Candy;
        Tail_GameManager.Total_Cake = Cash_Cake;
        Tail_GameManager.TotalAccumulDMG = Cash_TotalAccumulDMG;
        Tail_GameManager.TotalMaxDMG = Cash_TotalMaxDMG;
        Tail_GameManager.TotalMonsterDeadCNT = Cash_TotalMonsterDeadCNT;
        ClearTutorial = Convert.ToBoolean(clearTutorial);
        RabbitUnlock = Convert.ToBoolean(rabbitUnlock);
        PlayerCowStatAtkUpgradeCount = cowAtkUpgradeCount;
        PlayerCowStatHpUpgradeCount = cowHpUpgradeCount;
        PlayerRabbitStatAtkUpgradeCount = rabbitAtkUpgradeCount;
        PlayerRabbitStatHpUpgradeCount = rabbitHpUpgradeCount;
        AbilityPoint = abilityPoint;
    }
    public void LoadStatus()
    {
        Cash_Candy = Tail_GameManager.Total_Candy;
        Cash_Cake = Tail_GameManager.Total_Cake;
        Cash_TotalAccumulDMG = Tail_GameManager.TotalAccumulDMG;
        Cash_TotalMaxDMG = Tail_GameManager.TotalMaxDMG;
        Cash_TotalMonsterDeadCNT = Tail_GameManager.TotalMonsterDeadCNT;
    }
    IEnumerator CircleMove()    // 시작시 큰원 회전하고 옆으로 이동
    {
        //panel5.GetComponent<Tail_ImageRotate>().rotateSpeed = 150;
        //yield return new WaitForSeconds(0.2f);
        //for (int i = 0; i < 25; i++)
        //{
        //    if (i < 24)
        //    {
        //        panel5Pos.anchoredPosition = new Vector2(panel5Pos.anchoredPosition.x - 2 * i, panel5Pos.anchoredPosition.y);
        //        panel6Pos.anchoredPosition = new Vector2(panel6Pos.anchoredPosition.x - 2 * i, panel6Pos.anchoredPosition.y);
        //        yield return new WaitForSeconds(0.01f);
        //    }
        //    else
        //    {
        //        yield return new WaitForSeconds(0.3f);
        //        panel5.GetComponent<Tail_ImageRotate>().rotateSpeed = 15;
        //    }
        //}
        yield break;

    }
    IEnumerator CircleMoveNew()    // 시작시 큰원 회전하고 우측으로 이동
    {
        panel5.GetComponent<Tail_ImageRotate>().rotateSpeed = 150;

        float aValue = 0;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            CircleDarkPanel.GetComponent<Image>().color = new Color(CircleDarkPanel.GetComponent<Image>().color.r,
CircleDarkPanel.GetComponent<Image>().color.g, CircleDarkPanel.GetComponent<Image>().color.b, aValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(0.2f);
        for (int i = 0; i < 25; i++)
        {
            if (i < 24)
            {
                panel5Pos.anchoredPosition = new Vector2(panel5Pos.anchoredPosition.x + 1 * i, panel5Pos.anchoredPosition.y);
                CircleDarkPanelPos.anchoredPosition = new Vector2(CircleDarkPanelPos.anchoredPosition.x + 1 * i, CircleDarkPanelPos.anchoredPosition.y);
                yield return new WaitForSeconds(0.01f);
            }
            else
            {
                yield return new WaitForSeconds(0.3f);
                panel5.GetComponent<Tail_ImageRotate>().rotateSpeed = 15;
            }
        }
        CircleLinePanel.SetActive(true);
        StartMainMenuNew();
        yield break;

    }

    IEnumerator CircleMoveFirstStart()    // 게임 처음 시작시 화면 어두움 + 튜토리얼 강제 진행
    {
        float aValue = 0;
        float bValue = 20;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            bValue--;
            CircleDarkPanel.GetComponent<Image>().color = new Color(CircleDarkPanel.GetComponent<Image>().color.r,
CircleDarkPanel.GetComponent<Image>().color.g, CircleDarkPanel.GetComponent<Image>().color.b, aValue * 0.05f);
            panel1.GetComponent<Image>().color = new Color(panel1.GetComponent<Image>().color.r,
panel1.GetComponent<Image>().color.g, panel1.GetComponent<Image>().color.b, bValue * 0.05f);
            panel5.GetComponent<Image>().color = new Color(panel5.GetComponent<Image>().color.r,
panel5.GetComponent<Image>().color.g, panel5.GetComponent<Image>().color.b, bValue * 0.05f);
            panel6.GetComponent<Image>().color = new Color(panel6.GetComponent<Image>().color.r,
panel6.GetComponent<Image>().color.g, panel6.GetComponent<Image>().color.b, bValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }
        panel1.SetActive(false);
        panel5.SetActive(false);
        panel6.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("[Tail]StoryScene");
        yield break;

    }

    IEnumerator StartMenuSetting()  // 스타트 눌렀을때 이동을 끝마친 메뉴 상태, 돌아가기 버튼 눌렸을시 바로 나오는 화면
    {
        //panel7Pos.position = panel7PosSave;
        //panel7_2Pos.position = panel7_2PosSave;
        //panel8Pos.position = panel8PosSave;
        //panel8_2Pos.position = panel8_2PosSave;
        //panel9Pos.position = panel9PosSave;
        //panel9_2Pos.position = panel9_2PosSave;

        //panel7_3.SetActive(false);
        //StorePanel.SetActive(false);
        //yield return new WaitForSeconds(0.2f);
        //panel7.SetActive(true);
        //panel7_2.SetActive(true);
        //Button7.SetActive(true);
        //yield return new WaitForSeconds(0.2f);
        //panel8.SetActive(true);
        //panel8_2.SetActive(true);
        //Button8.SetActive(true);
        //yield return new WaitForSeconds(0.2f);
        //panel9.SetActive(true);
        //panel9_2.SetActive(true);
        //SettingPanel.SetActive(false);
        //Button9.SetActive(true);
        yield break;
    }
    IEnumerator StartMenuMove()     //  초기 원회전후 메뉴 생성되는 화면
    {
        //yield return new WaitForSeconds(1f);
        //panel7.SetActive(true);
        //panel7_2.SetActive(true);
        //Button7.SetActive(true);
        //yield return new WaitForSeconds(0.2f);
        //panel8.SetActive(true);
        //panel8_2.SetActive(true);
        //Button8.SetActive(true);
        //yield return new WaitForSeconds(0.2f);
        //panel9.SetActive(true);
        //panel9_2.SetActive(true);
        //SettingPanel.SetActive(false);
        //Button9.SetActive(true);

        //panel7PosSave = new Vector2(panel7Pos.position.x, panel7Pos.position.y);
        //panel7_2PosSave = new Vector2(panel7_2Pos.position.x, panel7_2Pos.position.y);
        //panel8PosSave = new Vector2(panel8Pos.position.x, panel8Pos.position.y);
        //panel8_2PosSave = new Vector2(panel8_2Pos.position.x, panel8_2Pos.position.y);
        //panel9PosSave = new Vector2(panel9Pos.position.x, panel9Pos.position.y);
        //panel9_2PosSave = new Vector2(panel9_2Pos.position.x, panel9_2Pos.position.y);

        yield break;
    }

    IEnumerator BackButtonClick()  // BackButton 눌렀을때
    {
        switch (MainStep)
        {
            case (int)MainMenuStep.DefaultMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                break;
            case (int)MainMenuStep.StageMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                StageSelectPanel.SetActive(false);
                break;
            case (int)MainMenuStep.StageMenuSelect:
                MainStep = (int)MainMenuStep.StageMenu;
                Stage1NoticePanel.SetActive(false);
                Stage2NoticePanel.SetActive(false);
                Stage3NoticePanel.SetActive(false);
                break;
            case (int)MainMenuStep.StoreMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                StorePanel.SetActive(false);
                break;
            case (int)MainMenuStep.SettingMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                SettingPanel.SetActive(false);
                break;
            case (int)MainMenuStep.MotherShipMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                MotherShipPanel.SetActive(false);
                break;
            case (int)MainMenuStep.MotherShipPlayerSelect:
                MainStep = (int)MainMenuStep.MotherShipMenu;
                PlayerStatBoxCowPanel.SetActive(false);
                PlayerStatBoxRabbitPanel.SetActive(false);
                break;
            case (int)MainMenuStep.DeveloperNameMenu:
                MainStep = (int)MainMenuStep.DefaultMenu;
                DeveloperNamePanel.SetActive(false);
                break;
            default:
                MainStep = (int)MainMenuStep.DefaultMenu;
                break;
        }


        yield break;
    }
    IEnumerator StageMenuMove()     //  stage 버튼 눌렀을시 메뉴들 이동
    {
        //for (int i = 0; i < 13; i++)
        //{
        //    panel8Pos.anchoredPosition = new Vector2(panel8Pos.anchoredPosition.x, panel8Pos.anchoredPosition.y + 4 * i);
        //    panel8_2Pos.anchoredPosition = new Vector2(panel8_2Pos.anchoredPosition.x, panel8_2Pos.anchoredPosition.y + 4 * i);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //panel8.SetActive(false);
        //panel8_2.SetActive(false);

        //for (int i = 0; i < 17; i++)
        //{
        //    panel9Pos.anchoredPosition = new Vector2(panel9Pos.anchoredPosition.x, panel9Pos.anchoredPosition.y + 4 * i);
        //    panel9_2Pos.anchoredPosition = new Vector2(panel9_2Pos.anchoredPosition.x, panel9_2Pos.anchoredPosition.y + 4 * i);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //panel9.SetActive(false);
        //panel9_2.SetActive(false);

        //for (int i = 0; i < 8; i++)
        //{
        //    panel7Pos.anchoredPosition = new Vector2(panel7Pos.anchoredPosition.x - 2 * i, panel7Pos.anchoredPosition.y);
        //    panel7_2Pos.anchoredPosition = new Vector2(panel7_2Pos.anchoredPosition.x - 2 * i, panel7_2Pos.anchoredPosition.y);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //Button7.SetActive(false);
        //Button8.SetActive(false);
        //Button9.SetActive(false);
        StageSelectPanel.SetActive(true);
        float aValue = 0;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            StageSelectPanel.GetComponent<Image>().color = new Color(StageSelectPanel.GetComponent<Image>().color.r,
StageSelectPanel.GetComponent<Image>().color.g, StageSelectPanel.GetComponent<Image>().color.b, aValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }

        yield break;
    }
    IEnumerator UpgradeMenuMove()   // upgrade 눌렀을시 메뉴 이동
    {
        //for (int i = 0; i < 13; i++)
        //{
        //    if (i == 10)
        //    {
        //        panel7.SetActive(false);
        //        panel7_2.SetActive(false);
        //        panel7_3.SetActive(false);
        //    }
        //    panel8Pos.anchoredPosition = new Vector2(panel8Pos.anchoredPosition.x, panel8Pos.anchoredPosition.y + 4 * i);
        //    panel8_2Pos.anchoredPosition = new Vector2(panel8_2Pos.anchoredPosition.x, panel8_2Pos.anchoredPosition.y + 4 * i);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //for (int i = 0; i < 17; i++)
        //{
        //    panel9Pos.anchoredPosition = new Vector2(panel9Pos.anchoredPosition.x, panel9Pos.anchoredPosition.y + 4 * i);
        //    panel9_2Pos.anchoredPosition = new Vector2(panel9_2Pos.anchoredPosition.x, panel9_2Pos.anchoredPosition.y + 4 * i);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //panel9.SetActive(false);
        //panel9_2.SetActive(false);

        //for (int i = 0; i < 8; i++)
        //{
        //    panel8Pos.anchoredPosition = new Vector2(panel8Pos.anchoredPosition.x - 2 * i, panel8Pos.anchoredPosition.y);
        //    panel8_2Pos.anchoredPosition = new Vector2(panel8_2Pos.anchoredPosition.x - 2 * i, panel8_2Pos.anchoredPosition.y);
        //    yield return new WaitForSeconds(0.01f);
        //}
        //Button8.SetActive(false);
        //Button9.SetActive(false);
        //yield return new WaitForSeconds(0.3f);
        //panel8.SetActive(false);
        //panel8_2.SetActive(false);

        StorePanel.SetActive(true);
        TotalCandyText.text = Cash_Candy.ToString();
        TotalCakeText.text = Cash_Cake.ToString();

        float aValue = 0;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            StorePanel.GetComponent<Image>().color = new Color(StorePanel.GetComponent<Image>().color.r,
StorePanel.GetComponent<Image>().color.g, StorePanel.GetComponent<Image>().color.b, aValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }

        yield break;
    }
    IEnumerator SettingMenuMove()
    {
        SettingPanel.SetActive(true);
        float aValue = 0;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            SettingPanel.GetComponent<Image>().color = new Color(SettingPanel.GetComponent<Image>().color.r,
SettingPanel.GetComponent<Image>().color.g, SettingPanel.GetComponent<Image>().color.b, aValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }

        yield break;
    }
    IEnumerator MotherShipMenuMove()
    {
        RabbitUnlock = true;

        MotherShipPanel.SetActive(true);
        float aValue = 0;
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            MotherShipPanel.GetComponent<Image>().color = new Color(MotherShipPanel.GetComponent<Image>().color.r,
MotherShipPanel.GetComponent<Image>().color.g, MotherShipPanel.GetComponent<Image>().color.b, aValue * 0.05f);
            yield return new WaitForSeconds(0.01f);
        }

        switch (playerID)
        {
            case 1:
                CowImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                RabbitImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                PigImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                CatImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                break;
            case 4:
                CowImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                PigImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                CatImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                RabbitImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                break;
            default:
                CowImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                RabbitImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                PigImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                CatImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                break;
        }
        if (RabbitUnlock)
        {
            RabbitImagePanel.transform.GetChild(1).GetComponent<Image>().color = new Color(255, 255, 255, 0);
        }
        if (PigUnlock)
        {
            PigImagePanel.transform.GetChild(1).GetComponent<Image>().color = new Color(255, 255, 255, 0);
        }
        if (CatUnlock)
        {
            CatImagePanel.transform.GetChild(1).GetComponent<Image>().color = new Color(255, 255, 255, 0);
        }

        yield break;
    }
    public void PlayerDamageSetButton()
    {
        PlayerDamage_MasterOption = Convert.ToInt32(playerDamageInputField.text);
    }

    public void TutorialStart()
    {
        GameStatusSave();
        SceneManager.LoadScene("[Tail]TutorialScene");
    }
    public void TutorialBoxOff()
    {
        MessageBoxPanel.SetActive(false);
    }
    public void Stage1SelectClick()
    {
        //GameObject gameObject = EventSystem.current.currentSelectedGameObject;
        stageID = EventSystem.current.currentSelectedGameObject.GetComponent<Tail_ObjectID>().stageID; // 클릭한 버튼의 stage ID

        //Vector3 targetPosition = gameObject.transform.position;
        //Vector3 velocity = Vector3.zero;

        //camera.transform.position = Vector3.SmoothDamp(camera.transform.position, targetPosition, ref velocity, 0.1f);
        //camera.transform.LookAt(targetPosition);
        //camera.orthographicSize = 5;

        audioController.PlaySound("MAINUICLICK");
        MainStep = (int)MainMenuStep.StageMenuSelect;
        Stage1NoticePanel.SetActive(true);
    }
    public void Stage2SelectClick()
    {
        stageID = EventSystem.current.currentSelectedGameObject.GetComponent<Tail_ObjectID>().stageID; // 클릭한 버튼의 stage ID

        audioController.PlaySound("MAINUICLICK");
        MainStep = (int)MainMenuStep.StageMenuSelect;
        Stage2NoticePanel.SetActive(true);
    }
    public void Stage3SelectClick()
    {
        stageID = EventSystem.current.currentSelectedGameObject.GetComponent<Tail_ObjectID>().stageID; // 클릭한 버튼의 stage ID

        audioController.PlaySound("MAINUICLICK");
        MainStep = (int)MainMenuStep.StageMenuSelect;
        Stage3NoticePanel.SetActive(true);
    }


    public void Stage1Start()       //Easy
    {
        switch (stageID)
        {
            case 1:
                StageNumer = 11;    // 1번 행성 1스테이지 클릭시 StageNumber =11 로 표기
                PlayerStartPosition = new Vector2(0, 0);
                break;
            case 2:
                StageNumer = 21;    // 2번 행성 1스테이지 클릭시 StageNumber =21 로 표기
                PlayerStartPosition = new Vector2(233, 0);
                break;
            case 3:
                StageNumer = 31;    // 3번 행성 1스테이지 클릭시 StageNumber =31 로 표기
                PlayerStartPosition = new Vector2(466, 0);
                break;
            default:
                break;
        }
        GameStatusSave();
        SceneManager.LoadScene("[Tail]StageScene");
    }

    public void Stage2Start()       // Normal
    {
        switch (stageID)
        {
            case 1:
                StageNumer = 12;    // 1번 행성 2스테이지 클릭시 StageNumber =12 로 표기
                break;
            case 2:
                StageNumer = 22;    // 2번 행성 2스테이지 클릭시 StageNumber =22 로 표기
                break;
            case 3:
                StageNumer = 32;    // 3번 행성 2스테이지 클릭시 StageNumber =32 로 표기
                break;
            default:
                break;
        }
        GameStatusSave();
        SceneManager.LoadScene("[Tail]StageScene");
    }
    public void Stage3Start()       //Hard
    {
        switch (stageID)
        {
            case 1:
                StageNumer = 13;    // 1번 행성 3스테이지 클릭시 StageNumber =13 로 표기
                break;
            case 2:
                StageNumer = 23;    // 2번 행성 3스테이지 클릭시 StageNumber =23 로 표기
                break;
            case 3:
                StageNumer = 33;    // 3번 행성 3스테이지 클릭시 StageNumber =33 로 표기
                break;
            default:
                break;
        }
        GameStatusSave();
        SceneManager.LoadScene("[Tail]StageScene");
    }

    //public void Stage1Start()
    //{
    //    SceneManager.LoadScene("Tail_Scene1");
    //}
    //public void Stage2Start()
    //{
    //    SceneManager.LoadScene("Tail_Scene2");
    //}
    //public void Stage3Start()
    //{
    //    SceneManager.LoadScene("Tail_Scene3");
    //}
    //public void Stage4Start()
    //{
    //    SceneManager.LoadScene("Tail_Scene4");
    //}
    //public void StageNewStart()
    //{
    //    SceneManager.LoadScene("Tail_New_Scene_World1");
    //}

    public void StoreBuyButton() // 특성 구입 버튼     !!!Scene0canvas 안에 버튼 찾아서 id 넣어줘야됨!!!
    {
        int buttonID = EventSystem.current.currentSelectedGameObject.GetComponent<Tail_ObjectID>().objectID;
        /*string ButtonName = EventSystem.current.currentSelectedGameObject.name;*/ //일단 미사용

        foreach (KeyValuePair<int, string> pair in DataBox.StoreCandyIDString)
        {
            if (pair.Key == buttonID)   // 현재 누른 버튼 ID 랑 일치하는 Dictionary의 ID면
            {
                price_Candy = DataBox.StoreCandyIDPrice[buttonID];  // 구입에 필요한 candy값은 해당 ID와 매칭되는 Price 들고옴
                stringBonus = pair.Value;                           // 어떤 보너스인지 string에 저장
            }
        }
        if (price_Candy > 0)
        {
            if (Cash_Candy >= price_Candy)
            {
                Cash_Candy -= price_Candy;
                Tail_GameManager.CheckisTotalGameBonus[DataBox.StoreBonusIntString[stringBonus]] = true; // 구입된 보너스 저장시키기위해 
                StoreTextOff(EventSystem.current.currentSelectedGameObject);
                price_Candy = 0;
                // 스테이터스 저장
                StoreStatusSave();
                // 캔디 케잌 업데이트
                TotalCandyText.text = Cash_Candy.ToString();

                // 효과 적용
                StoreBonusEffectOn();
                return;
            }
        }

        foreach (KeyValuePair<int, string> pair in DataBox.StoreCakeIDString)   // 만일 캔디구입이 아니면 케잌으로 넘어감
        {
            if (pair.Key == buttonID)
            {
                price_Cake = DataBox.StoreCakeIDPrice[buttonID];
                stringBonus = pair.Value;
            }
        }
        if (price_Cake > 0)
        {
            if (Cash_Cake >= price_Cake)
            {
                Cash_Cake -= price_Cake;
                StoreTextOff(EventSystem.current.currentSelectedGameObject);
                price_Cake = 0;
                // 스테이터스 저장
                StoreStatusSave();
                // 캔디 케잌 업데이트
                TotalCakeText.text = Cash_Cake.ToString();

                // 구입 효과 적용
                StoreBonusEffectOn();
            }
        }
    }



    void StoreTextOff(GameObject gameObject)        // 구입한건지 확인하기위해 색변화, 구입 버튼 false로 재구매 방지
    {

        gameObject.transform.parent.GetComponent<Image>().color =
            new Color(gameObject.transform.parent.GetComponent<Image>().color.r, gameObject.transform.parent.GetComponent<Image>().color.g,
            gameObject.transform.parent.GetComponent<Image>().color.b, 1); // 버튼이 포함된 Panel 이미지 색깔 변경
        gameObject.SetActive(false);    //버튼 false 


    }
    void StoreLoad() // Scene0 입장시 스토어 세팅(이미 산거 OFF) 로드
    {
        // Store에서 구입하는UI 칸모음인 StoreContent를 불러옴
        //try
        //{
        //    StoreContent = GameObject.FindWithTag("StoreContent");         //  find로 왜 안될까...
        //    StoreContent = GameObject.Find("Canvas_Scene0_Only").transform.Find("StoreContent").gameObject;
        //}
        //catch
        //{
        //    Debug.Log("Cannot Find StoreContent");
        //}
        int buttonNum = 0;
        string buttonString;
        int selectNum = 0;
        int ContentBoxNum = StoreContent.transform.childCount;    //컨텐트 박수 수 중요!!!!!!!!!!! 컨텐츠 박스 총수 (보이지 않게 해둔 박스 포함)
        int childNum = StoreContent.transform.GetChild(1).transform.childCount - 1; // 컨텐트박스안에있는 목록 수( 버튼을 가장 끝(밑)에 위치, 텍스트 이미지 이런거 제일 밑으로) 0번부터시작이라 -1 필수
        for (int i = 1; i < ContentBoxNum; i++)     // i =1 부터 0번째는 칸크기 맞춤을 위한 빈칸   50 -> 컨텐박스 수
        {
            buttonNum = StoreContent.transform.GetChild(i).GetChild(childNum).GetComponent<Tail_ObjectID>().objectID;    // 버튼에 있는 ID 불러옴 !!!!버튼 4번째위치로 고정
            if (buttonNum == 0) // 칸 더 가져올게 없으면 세팅 끝
            {
                return;
            }
            if (buttonNum < 1100) // Candy로 구입하는거면
            {
                buttonString = DataBox.StoreCandyIDString[buttonNum];   //   버튼 ID 와 매칭되는 String 가져옴
            }
            else  //Cake로 구입하는 거면
            {
                buttonString = DataBox.StoreCakeIDString[buttonNum];
            }
            selectNum = DataBox.StoreBonusIntString[buttonString];   //   String 에 해당되는 해금효과 번호가져옴    (button 1000번꺼면 0번꺼)
            if (Tail_GameManager.CheckisTotalGameBonus[selectNum] == true)    // 저장된 보너스에 매칭되는 숫자에 해당하는 값이 True면 
            {
                StoreTextOff(StoreContent.transform.GetChild(i).GetChild(childNum).gameObject);        // 이미 구입된 보너스로 처리
            }
        }
    }

    void StoreBonusEffectOn()   //구입한 보너스 효과 실행시키기 (전체)
    {
        for (int i = 0; i < (int)BonusNum.BonusNum; i++)
        {
            if (isDeveloperMode == true)         // 개발자 모드일시 모든 기능 해금 
            {
                Tail_GameManager.CheckisTotalGameBonus[i] = true;
            }
            if (Tail_GameManager.CheckisTotalGameBonus[i] == true)  // Tail_Data  //  Bonus, 해금효과 칸과 매칭시켜서 작성
            {
                if (i == 0 || i == 1)         //InitalTailBonus_1 , InitalTailBonus_2
                {
                    if (!Tail_GameManager.CheckisTotalGameBonus[0] && !Tail_GameManager.CheckisTotalGameBonus[1])   //일단 하드코딩 꼬리 증가1 혹은 꼬리 증가2 중에 하나도 안켜졌으면
                    {
                        Tail_DataBox.initialTailSpawnCNT = 0;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[0] && !Tail_GameManager.CheckisTotalGameBonus[1])
                    {
                        Tail_DataBox.initialTailSpawnCNT = 1;
                    }
                    else if (!Tail_GameManager.CheckisTotalGameBonus[0] && Tail_GameManager.CheckisTotalGameBonus[1])
                    {
                        Tail_DataBox.initialTailSpawnCNT = 1;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[0] && Tail_GameManager.CheckisTotalGameBonus[1])
                    {
                        Tail_DataBox.initialTailSpawnCNT = 2;
                    }
                }
                if (i == 2)
                {
                    if (!Tail_GameManager.CheckisTotalGameBonus[2])
                    {
                        Tail_DataBox.initialRouletteCNT = 0;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[2])
                    {
                        Tail_DataBox.initialRouletteCNT = 1;
                    }
                }
                if (i == 100)
                {
                    if (!Tail_GameManager.CheckisTotalGameBonus[100])
                    {
                        Tail_GameManager.isDashUnlock = false;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[100])
                    {
                        Tail_GameManager.isDashUnlock = true;
                    }
                }
                if (i == 101)
                {
                    if (!Tail_GameManager.CheckisTotalGameBonus[101])
                    {
                        Tail_GameManager.isTailChargeAttackUnlock = false;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[101])
                    {
                        Tail_GameManager.isTailChargeAttackUnlock = true;
                    }
                }
                if (i == 102)
                {
                    if (!Tail_GameManager.CheckisTotalGameBonus[102])
                    {
                        Tail_GameManager.isStackAttackUnlock = false;
                    }
                    else if (Tail_GameManager.CheckisTotalGameBonus[102])
                    {
                        Tail_GameManager.isStackAttackUnlock = true;
                    }
                }
            }
        }
    }
    static GameObject SelectObject;
    static GameObject SelectObject_Old;
    public void PlayerSelectButtonClick()
    {
        playerID = EventSystem.current.currentSelectedGameObject.GetComponent<Tail_ObjectID>().PlayerID; // 클릭한 버튼의 stage ID
        //SelectObject = EventSystem.current.currentSelectedGameObject.gameObject.transform.parent.gameObject; // 클릭한 버튼의 부모오브젝트
        //if(SelectObject_Old == null)
        //{
        //    SelectObject_Old = SelectObject;
        //}

        switch (playerID)
        {
            case 1:
                PlayerStatBoxPanel.SetActive(true);
                PlayerStatAtkText.text = (50 + PlayerCowStatAtkUpgradeCount * 5).ToString();
                PlayerStatHpText.text = (100 + PlayerCowStatHpUpgradeCount * 10).ToString();
                //PlayerSkillImage.GetComponent<Image>().sprite = Resources.Load("Tail_Prefab/PlayerBulletFireBall", typeof(Sprite)) as Sprite;
                PlayerSkillImage.GetComponent<Image>().sprite = (Resources.Load<GameObject>("Tail_Prefab/PlayerBulletFireBall")).GetComponent<SpriteRenderer>().sprite;
                PlayerAbilityPointText.text = AbilityPoint.ToString();
                //PlayerStatBoxCowPanel.SetActive(true);
                //PlayerStatBoxRabbitPanel.SetActive(false);
                CowImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                RabbitImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                audioController.PlaySound("MAINUICLICK");
                MainStep = (int)MainMenuStep.MotherShipPlayerSelect;
                UpgradeTextUpdate();
                break;
            case 4:
                if (RabbitUnlock)
                {
                    PlayerStatBoxPanel.SetActive(true);
                    PlayerStatAtkText.text = (30 + PlayerRabbitStatAtkUpgradeCount * 3).ToString();
                    PlayerStatHpText.text = (100 + PlayerRabbitStatHpUpgradeCount * 10).ToString();
                    //PlayerSkillImage.GetComponent<Image>().sprite = Resources.Load("Tail_Prefab/PlayerBulletWindBall", typeof(Sprite)) as Sprite;
                    PlayerSkillImage.GetComponent<Image>().sprite = (Resources.Load<GameObject>("Tail_Prefab/PlayerBulletWindBall")).GetComponent<SpriteRenderer>().sprite;
                    PlayerAbilityPointText.text = AbilityPoint.ToString();
                    //PlayerStatBoxRabbitPanel.SetActive(true);
                    //PlayerStatBoxCowPanel.SetActive(false);
                    CowImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 0.5f);
                    RabbitImagePanel.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                    audioController.PlaySound("MAINUICLICK");
                    MainStep = (int)MainMenuStep.MotherShipPlayerSelect;
                    UpgradeTextUpdate();
                }
                break;
            default:
                break;
        }

        //SelectObject_Old = SelectObject;

    }
    public void StatSelectButtonClick()
    {
        if (PlayerSelectNum != playerID)
        {
            PlayerSelectNum = playerID;

            audioController.PlaySound("MAINUICLICK");
            MainStep = (int)MainMenuStep.MotherShipPlayerSelect;

        }
    }

    public void TogglePanelOpen()
    {
        if (MenuToggleOpenPanel.activeSelf)
        {
            audioController.PlaySound("MAINUICLICK");
            MenuTogglePanel.SetActive(true);
            MenuToggleOpenPanel.SetActive(false);
        }
    }
    public void TogglePanelClose()
    {

        audioController.PlaySound("MAINUICLICK");
        MenuTogglePanel.SetActive(false);
        MenuToggleOpenPanel.SetActive(true);

    }
    public void DeveloperNameButtonClick()
    {
        DeveloperNamePanel.SetActive(true);
        MainStep = (int)MainMenuStep.DeveloperNameMenu;
        audioController.PlaySound("MAINUICLICK");
        StartCoroutine(DeveloperNameanimation());
    }
    IEnumerator DeveloperNameanimation()
    {
        string m_text = "Made By MOLMOL TEAM\r\n\r\n강우진\r\n조성익\r\n임태균\r\n조정익\r\n\r\nThanks For Playing";
        yield return new WaitForSeconds(1.0f);
        for (int i = 0; i < m_text.Length; i++)
        {
            DeveloperNameText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.07f);
        }
        yield return new WaitForSeconds(0.5f);
        tx.text = "";
        yield return new WaitForSeconds(0.2f);
        tx.text = m_text;
        yield return new WaitForSeconds(0.2f);
        tx.text = "";
        yield return new WaitForSeconds(0.2f);
        tx.text = m_text;

        yield break;
    }

    public void PlayerAtkUpgradeButton()
    {
        if (AbilityPoint > 0)
        {
            AbilityPoint--;
            switch (playerID)
            {
                case 1:
                    PlayerCowStatAtkUpgradeCount++;
                    break;
                case 4:
                    if (RabbitUnlock)
                    {
                        PlayerRabbitStatAtkUpgradeCount++;
                    }
                    break;
                default:
                    break;

            }
            UpgradeTextUpdate();
        }
    }
    public void PlayerHpUpgradeButton()
    {
        if (AbilityPoint > 0)
        {
            AbilityPoint--;
            switch (playerID)
            {
                case 1:
                    PlayerCowStatHpUpgradeCount++;
                    break;
                case 4:
                    if (RabbitUnlock)
                    {
                        PlayerRabbitStatHpUpgradeCount++;
                    }
                    break;
                default:
                    break;

            }
            UpgradeTextUpdate();
        }
    }
    public void UpgradeTextUpdate()
    {
        PlayerAbilityPointText.text = AbilityPoint.ToString();
        switch (playerID)
        {
            case 1:
                PlayerStatAtkText.text = (50 + PlayerCowStatAtkUpgradeCount * 5).ToString();
                PlayerStatHpText.text = (100 + PlayerCowStatHpUpgradeCount * 10).ToString();
                break;
            case 4:
                if (RabbitUnlock)
                {
                    PlayerStatAtkText.text = (30 + PlayerRabbitStatAtkUpgradeCount * 3).ToString();
                    PlayerStatHpText.text = (100 + PlayerRabbitStatHpUpgradeCount * 10).ToString();
                }
                break;
            default:
                break;

        }
    }
    public void PlayerUpgradeResetButton()
    {
        AbilityPoint = 5;
        PlayerCowStatHpUpgradeCount = 0;
        PlayerCowStatHpUpgradeCount = 0;
        PlayerRabbitStatAtkUpgradeCount = 0;
        PlayerRabbitStatHpUpgradeCount = 0;
        PlayerAbilityPointText.text = AbilityPoint.ToString();
        switch (playerID)
        {
            case 1:
                PlayerStatAtkText.text = (50 + PlayerCowStatHpUpgradeCount * 5).ToString();
                PlayerStatHpText.text = (100 + PlayerCowStatHpUpgradeCount * 10).ToString();
                break;
            case 4:
                if (RabbitUnlock)
                {
                    PlayerStatAtkText.text = (30 + PlayerRabbitStatAtkUpgradeCount * 3).ToString();
                    PlayerStatHpText.text = (100 + PlayerRabbitStatHpUpgradeCount * 10).ToString();
                }
                break;
            default:
                break;

        }
    }

    public void DeleteAllSaveButton()        // 기기에 저장된 값 모두 초기화  , 필요한 경우에만 활성화 시켜서 사용, 나중에 setting에 넣을예정
    {
        PlayerPrefs.DeleteAll();
    }

}

