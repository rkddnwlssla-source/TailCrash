using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Drawing;
using Color = UnityEngine.Color;

public class Tail_SceneControl : MonoBehaviour
{
    [HideInInspector] public static int SceneIndex;  // 씬 넘버
    [HideInInspector] public string Scenename;  // 현재 씬 이름
    [HideInInspector] public int Scenenum;  // 현재 씬 번호
    [HideInInspector] public Tail_Player player;
    [HideInInspector] public Tail_GameManager gameManager;
    [HideInInspector] Tail_DataBox DataBox;
    Text tx1;
    Text tx2;
    Text tx3;
    Text tx4;
    Text tx5;
    Text tx6;
    Text tx7;
    Text tx8;
    Text tx9;
    Text ClearStageAchiveText;
    Text ClearGameAchiveText;
    Text ClearCandyText;
    Text ClearCakeText;
    private string m_text1 = "Stage 1";
    private string m_text2 = "Start !";
    private string m_text3 = "Clear !";

    GameObject panel1;
    GameObject panel2;
    GameObject panel3;
    GameObject GameClearPanel;
    GameObject panel5;
    GameObject panel6;
    GameObject GameClearAchivePanel;
    [HideInInspector]public GameObject PausePanel;
    GameObject ClearBlackPanel;

    Image SolarBeamStar_1;
    Image SolarBeamStar_2;
    Image SolarBeamStar_3;
    Image IronTailStar_1;
    Image IronTailStar_2;
    Image IronTailStar_3;
    Image SuperSonicTailImage_1;
    Image SuperSonicTailImage_2;
    Image SuperSonicTailImage_3;

    Slider TailDurationGagueSlider;

    [HideInInspector] public bool isClear;
    int clear_var;
    float tailCost_var;
    int speedA_var; int speedB_var; int speedC_var;
    Color targetColorA; Color targetColorB; Color targetColorC;

    public static Tail_SceneControl tail_SceneControl;
    public static Tail_SceneControl GetInstance_SceneControl() { return tail_SceneControl; } // 다른 매니저에서 Tail_SceneControl 불러오는 함수 

    //etc
    string strSave1;
    string strSave2;
    int timerVar;
    int countCheck;

    enum Texts   // Hierarchy 창에있는 name 그대로 입력
    {
        Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, comboText,
        AchiveText1, ClearStageAchiveText, ClearGameAchiveText, ClearCandyText, ClearCakeText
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
        TailSelectImage_1, TailSelectImage_2, TailSelectImage_3
    }
    enum Sliders
    {
        TailGagueSlider, TailDurationGagueSlider
    }


    private void Awake()
    {
        //초기화
        try
        {
            GameObject go = GameObject.Find("SceneController");
            tail_SceneControl = go.GetComponent<Tail_SceneControl>();
        }
        catch
        {
            Debug.Log("Cannot Find SceneController");
        }
        Scenename = SceneManager.GetActiveScene().name;
        Scenenum = SceneManager.GetActiveScene().buildIndex;
    }

    void Start()
    {
        //Tail_UIManager.GetInstance_UIManager().Bind<Text>(typeof(Texts));
        //Tail_UIManager.GetInstance_UIManager().Bind<GameObject>(typeof(GameObjects));
        tx1 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text1);
        tx2 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text2);
        tx3 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text3);
        tx4 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text4);
        tx5 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text5);
        tx6 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text6);
        tx7 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text7);
        tx8 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text8);
        tx9 = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.Text9);
        ClearStageAchiveText = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.ClearStageAchiveText);
        ClearGameAchiveText = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.ClearGameAchiveText);
        ClearCandyText = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.ClearCandyText);
        ClearCakeText = Tail_UIManager.GetInstance_UIManager().Get<Text>((int)Texts.ClearCakeText);
        panel1 = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.Panel1);
        panel2 = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.Panel2);
        panel3 = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.Panel3);
        GameClearPanel = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.GameClearPanel);
        GameClearAchivePanel = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.GameClearAchivePanel);
        panel5 = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.Panel5);
        panel6 = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.Panel6);
        PausePanel = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.PausePanel);
        ClearBlackPanel = Tail_UIManager.GetInstance_UIManager().Get<GameObject>((int)GameObjects.ClearBlackPanel);
        SolarBeamStar_1 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SolarBeamStar_1);
        SolarBeamStar_2 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SolarBeamStar_2);
        SolarBeamStar_3 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SolarBeamStar_3);
        IronTailStar_1 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.IronTailStar_1);
        IronTailStar_2 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.IronTailStar_2);
        IronTailStar_3 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.IronTailStar_3);
        SuperSonicTailImage_1 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SuperSonicTailImage_1);
        SuperSonicTailImage_2 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SuperSonicTailImage_2);
        SuperSonicTailImage_3 = Tail_UIManager.GetInstance_UIManager().Get<Image>((int)Images.SuperSonicTailImage_3);
        TailDurationGagueSlider = Tail_UIManager.GetInstance_UIManager().Get<Slider>((int)Sliders.TailDurationGagueSlider);
        TailDurationGagueSlider.GetComponent<Slider>().value = 1;
        player = Tail_Player.GetInstance_Player();          // Player 가져옴
        gameManager = Tail_GameManager.GetInstance_GameManager();       // Gamemanager 가져옴
        DataBox = Tail_DataBox.GetInstance_DataManager();
        isClear = false;
        if (Scenename == "[Tail]StageScene")     // 실제 Scene 이름 가져옴
        {
            switch(Tail_Scene0Control.StageNumer)
            {
                case 11:
                    m_text1 = "Stage 1-Easy";
                    break;
                case 12:
                    m_text1 = "Stage 1-Normal";
                    break;
                case 13:
                    m_text1 = "Stage 1-Hard";
                    break;
                default:
                    m_text1 = "Stage 1-Easy";
                    break;
            }
        }
        else if (Scenename == "Tail_Scene2")
        {
            m_text1 = "Stage 2";
        }
        else if (Scenename == "Tail_Scene3")
        {
            m_text1 = "Stage 3";
        }
        else if (Scenename == "Tail_Scene4")
        {
            m_text1 = "Stage 4";
        }
        StartCoroutine(Typing1());
    }


    void Update()
    {
        if (player.headEnhance_point < 1)       // 머리 강화 조합 표시 UI
        {
            panel2.SetActive(false);
        }
        else if(player.headEnhance_point >=1 && player.headEnhance_point < 3)
        {
            panel2.SetActive(true);
            tx2.text = player.headEnhance_point.ToString() + " / " + "3";
            SolarBeamStar_1.gameObject.SetActive(false);
            SolarBeamStar_2.gameObject.SetActive(false);
            SolarBeamStar_3.gameObject.SetActive(false);
        }
        else if (player.headEnhance_point >= 3 && player.headEnhance_point < 4)
        {
            tx2.text = player.headEnhance_point.ToString() + " / " + "4";
            SolarBeamStar_1.gameObject.SetActive(false);
            SolarBeamStar_2.gameObject.SetActive(false);
            SolarBeamStar_3.gameObject.SetActive(false);
        }
        else if (player.headEnhance_point >= 4 && player.headEnhance_point < 5)
        {
            tx2.text = player.headEnhance_point.ToString() + " / " + "5";
            SolarBeamStar_1.gameObject.SetActive(true);
            SolarBeamStar_2.gameObject.SetActive(false);
            SolarBeamStar_3.gameObject.SetActive(false);
        }
        else if (player.headEnhance_point >= 5 && player.headEnhance_point < 6)
        {
            tx2.text = player.headEnhance_point.ToString() + " / " + "6";
            SolarBeamStar_1.gameObject.SetActive(true);
            SolarBeamStar_2.gameObject.SetActive(true);
            SolarBeamStar_3.gameObject.SetActive(false);
        }
        else if (player.headEnhance_point >= 6)
        {
            tx2.text = player.headEnhance_point.ToString() + " / " + "6";
            SolarBeamStar_1.gameObject.SetActive(false);
            SolarBeamStar_2.gameObject.SetActive(false);
            SolarBeamStar_3.gameObject.SetActive(true);
        }

        if (player.tailEnhance_point < 1)   // 꼬리 강화 조합 표시 UI
        {
            panel3.SetActive(false);
        }    
        else if (player.tailEnhance_point >= 1 && player.tailEnhance_point < 3)
        {
            panel3.SetActive(true);
            tx3.text = player.tailEnhance_point.ToString() + " / " + "3";
            IronTailStar_1.gameObject.SetActive(false);
            IronTailStar_2.gameObject.SetActive(false);
            IronTailStar_3.gameObject.SetActive(false);
        }
        else if (player.tailEnhance_point >= 3 && player.tailEnhance_point < 4)
        {
            tx3.text = player.tailEnhance_point.ToString() + " / " + "4";
            IronTailStar_1.gameObject.SetActive(false);
            IronTailStar_2.gameObject.SetActive(false);
            IronTailStar_3.gameObject.SetActive(false);
        }
        else if (player.tailEnhance_point >= 4 && player.tailEnhance_point < 5)
        {
            tx3.text = player.tailEnhance_point.ToString() + " / " + "5";
            IronTailStar_1.gameObject.SetActive(true);
            IronTailStar_2.gameObject.SetActive(false);
            IronTailStar_3.gameObject.SetActive(false);
        }
        else if (player.tailEnhance_point >= 5 && player.tailEnhance_point < 6)
        {
            tx3.text = player.tailEnhance_point.ToString() + " / " + "6";
            IronTailStar_1.gameObject.SetActive(true);
            IronTailStar_2.gameObject.SetActive(true);
            IronTailStar_3.gameObject.SetActive(false);
        }
        else if (player.tailEnhance_point >= 6)
        {
            tx3.text = player.tailEnhance_point.ToString() + " / " + "6";
            IronTailStar_1.gameObject.SetActive(false);
            IronTailStar_2.gameObject.SetActive(false);
            IronTailStar_3.gameObject.SetActive(true);
        }


        if (player.speedEnhance_pointA >= 1)    // 속도 증가 조합 UI
        {
            targetColorA.a = 1f;
            SuperSonicTailImage_1.color = new Color(SuperSonicTailImage_1.color.r, SuperSonicTailImage_1.color.g, SuperSonicTailImage_1.color.b, targetColorA.a);
            speedA_var = 1;
        }
        else
        {
            targetColorA.a = 0.3f;
            SuperSonicTailImage_1.color = new Color(SuperSonicTailImage_1.color.r, SuperSonicTailImage_1.color.g, SuperSonicTailImage_1.color.b, targetColorA.a);
            speedA_var = 0;
        }
        if (player.speedEnhance_pointB >= 1)
        {

            targetColorB.a = 1f;
            SuperSonicTailImage_2.color = new Color(SuperSonicTailImage_2.color.r, SuperSonicTailImage_2.color.g, SuperSonicTailImage_2.color.b, targetColorB.a);
            speedB_var = 1;
        }
        else
        {
            targetColorB.a = 0.3f;
            SuperSonicTailImage_2.color = new Color(SuperSonicTailImage_2.color.r, SuperSonicTailImage_2.color.g, SuperSonicTailImage_2.color.b, targetColorB.a);
            speedB_var = 0;
        }
        if (player.speedEnhance_pointC >= 1)
        {
            targetColorC.a = 1f;
            SuperSonicTailImage_3.color = new Color(SuperSonicTailImage_3.color.r, SuperSonicTailImage_3.color.g, SuperSonicTailImage_3.color.b, targetColorC.a);
            speedC_var = 1;
        }
        else
        {
            targetColorC.a = 0.3f;
            SuperSonicTailImage_3.color = new Color(SuperSonicTailImage_3.color.r, SuperSonicTailImage_3.color.g, SuperSonicTailImage_3.color.b, targetColorC.a);
            speedC_var = 0;
        }

        if(speedA_var+ speedB_var+ speedC_var < 1)
        {
            panel6.SetActive(false);
        }
        else if (speedA_var + speedB_var + speedC_var >= 1)
        {
            panel6.SetActive(true);
            tx9.text = (speedA_var + speedB_var + speedC_var).ToString() + " / " + "3";
        }
        

        if (isClear == true && clear_var == 0)  // 스테이지 클리어시 등장
        {           
            StartCoroutine(Typing2());
            StopCoroutine(Typing2());

            isClear = false;
            clear_var = 1;
        }

        if (player.tailCost != tailCost_var)
        {
            tx8.text = "COST = " + player.tailCost.ToString();
            tailCost_var = player.tailCost;
            if (tailCost_var >= 0 && tailCost_var < 5)
            {
                panel5.GetComponent<Image>().color = new Color(80f / 255f, 255f / 255f, 121f / 255f);
                StopCoroutine(TurnColor(panel5));
            }
            else if (tailCost_var >= 5 && tailCost_var < 10)
            {
                panel5.GetComponent<Image>().color = new Color(239f / 255f, 255f / 255f, 78f / 255f);
            }
            else if (tailCost_var >= 10 && tailCost_var < 15)
            {
                panel5.GetComponent<Image>().color = new Color(255f / 255f, 170f / 255f, 78f / 255f);
            }
            else if (tailCost_var >= 15 && tailCost_var < 20)
            {
                panel5.GetComponent<Image>().color = new Color(255f / 255f, 80f / 255f, 43f / 255f);
            }
            else if (tailCost_var >= 20 && tailCost_var < 25)
            {
                panel5.GetComponent<Image>().color = new Color(205f / 255f, 0f / 255f, 219 / 255f);
                StopCoroutine(TurnColor(panel5));
            }
            else if (tailCost_var >= 25)
            {
                panel5.GetComponent<Image>().color = new Color(205f / 255f, 0f / 255f, 219 / 255f);
                StartCoroutine(TurnColor(panel5));
            }
        }

        if (player.tailCount > player.tailDurationStartNum)
        {
            TailDurationGagueSlider.gameObject.SetActive(true);
            if (countCheck != player.tailCount)
            {
                countCheck= player.tailCount;
                timerVar = (int)player.timerTail;
            }
            TailDurationGagueSlider.value = (player.timerTail/timerVar);
            if(TailDurationGagueSlider.value > 0.66f)
            {
                TailDurationGagueSlider.fillRect.GetComponent<Image>().color = new Color(255f / 255f, 224f / 255f, 0);
            }
            else if (TailDurationGagueSlider.value < 0.66f && TailDurationGagueSlider.value > 0.33f)
            {
                TailDurationGagueSlider.fillRect.GetComponent<Image>().color = new Color(255f / 255f, 151f / 255f, 0);
            }
            else if (TailDurationGagueSlider.value < 0.33f)
            {
                TailDurationGagueSlider.fillRect.GetComponent<Image>().color = new Color(255f / 255f, 32f / 255f, 0);
            }

        }
        else
        {
            TailDurationGagueSlider.gameObject.SetActive(false);
        }
    }
    IEnumerator Typing1()
    {
        yield return new WaitForSeconds(0.5f);
        for (int i = 0; i < m_text1.Length; i++)
        {
            tx1.text = m_text1.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(0.3f);
        tx1.text = "";
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < m_text2.Length; i++)
        {
            tx1.text = m_text2.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        tx1.text = "";
        yield return new WaitForSeconds(0.2f);
        tx1.text = m_text2;
        yield return new WaitForSeconds(0.2f);
        tx1.text = "";
        yield return new WaitForSeconds(0.2f);
        tx1.text = m_text2;
        yield return new WaitForSeconds(0.3f);
        tx1.text = "";
        panel1.SetActive(false);
        yield break;
    }
    IEnumerator Typing2()
    {
        panel1.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        for (int i = 0; i < m_text1.Length; i++)
        {
            tx1.text = m_text1.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(0.3f);
        tx1.text = "";
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < m_text2.Length; i++)
        {
            tx1.text = m_text3.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        tx1.text = "";
        yield return new WaitForSeconds(0.2f);
        tx1.text = m_text3;
        yield return new WaitForSeconds(0.2f);
        tx1.text = "";
        yield return new WaitForSeconds(0.2f);
        tx1.text = m_text3;
        yield return new WaitForSeconds(3f);
        tx1.text = "";
        panel1.SetActive(false);

        yield return new WaitForSeconds(0.5f);
        GameClearAchivePanel.SetActive(true);
        GameClearPanel.SetActive(true);
        StartCoroutine(AchiveTyping1());
        StartCoroutine(AchiveTyping2());
        StartCoroutine(ClearBlackOut());
        tx4.text = "머리공격 누적 데미지 : " + player.GetComponent<Tail_Player>().headDamage_Accumulated.ToString();
        tx5.text = "머리공격 최대 데미지 : " + player.GetComponent<Tail_Player>().headDamage_Maximum.ToString();
        tx6.text = "꼬리공격 누적 데미지 : " + player.GetComponent<Tail_Player>().tailDamage_Accumulated.ToString();
        tx7.text = "꼬리공격 최대 데미지 : " + player.GetComponent<Tail_Player>().tailDamage_Maximum.ToString();

        yield return new WaitForSeconds(100f);
        GameClearPanel.SetActive(false);
        GameClearAchivePanel.SetActive(false);

        yield break;
    }
    IEnumerator AchiveTyping1() // 스테이지 업적 표시
    {
        string[] str = gameManager.AchStageText.Split(','); // 게임메니저에 저장된 값 가져와서
        for (int i = 0; i < str.Length; i++) 
        {
            strSave1 += str[i] + "\r\n";
        }
        ClearCandyText.text = "x"+Tail_GameManager.Stage_Candy.ToString(); // 획득 갯수 표시
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < strSave1.Length; i++)   // 한글자씩 표시
        {
            ClearStageAchiveText.text = strSave1.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }
        yield break;
    }
    IEnumerator AchiveTyping2()
    {
        string[] str = gameManager.AchGameText.Split(','); // 게임메니저에 저장된 값 가져와서
        for (int i = 0; i < str.Length; i++)
        {
            strSave2 += str[i] + "\r\n";
        }
        ClearCakeText.text = "x" + Tail_GameManager.Stage_Cake.ToString();
        yield return new WaitForSeconds(0.3f);
        for (int i = 0; i < strSave2.Length; i++)   // 한글자씩 표시
        {
            ClearGameAchiveText.text = strSave2.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }
        yield break;
    }
    IEnumerator TurnColor(GameObject panel)
    {
        int x = Random.Range(1, 101);
        int y = Random.Range(1, 101);
        int z = Random.Range(1, 101);
        panel.GetComponent<Image>().color = new Color(0.01f * x, 0.01f * y, 0.01f * z, 1);
        yield return new WaitForSeconds(0.05f);
        if ((tailCost_var >= 25))
        {
            StartCoroutine(TurnColor(panel));
        }
    }
    IEnumerator ClearBlackOut() // 게임 클리어시 화면 어두워 지게
    {
        ClearBlackPanel.SetActive(true);

        for (int i = 1; i < 21; i++)
        {
            ClearBlackPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.05f*i);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void GoScene0()
    {
        SceneManager.LoadScene(0);
    }
    public void GoSceneNext()
    {
        SceneManager.LoadScene(Scenenum + 1);
    }

    public void LoadLobbyButton() //로비로 이동 버튼
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
        public void GameCloseButton() //게임종료 버튼
    {
        Time.timeScale = 1;
        Application.Quit();
    }

}
