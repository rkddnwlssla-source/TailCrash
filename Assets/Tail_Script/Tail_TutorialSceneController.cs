using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Drawing;
using Color = UnityEngine.Color;
using System;

public class Tail_TutorialSceneController : MonoBehaviour
{


    public static Tail_TutorialSceneController tail_TutorialSceneControl;
    public static Tail_TutorialSceneController GetInstance_SceneControl() { return tail_TutorialSceneControl; } // 다른 매니저에서 Tail_SceneControl 불러오는 함수 

    public GameObject TalkPanel;
    public GameObject TutorialQuestPanel;    // 튜토리얼 목표 알림
    public GameObject ForceMark1;
    public GameObject ForceMark2;
    RectTransform ForceMark1Pos;
    RectTransform ForceMark2Pos;
    public Tail_Player player;
    int currentStep;
    float timer;
    bool corRunning;
    GameObject monsterSpawner1;
    GameObject monsterSpawner2;
    GameObject monsterSpawner3;
    public Tail_ObjectManager objectManager;
    int remainEnemyCount;
    bool DoAct3;
    bool DoAct4;
    bool DoAct5;
    public GameObject Tail;
    [HideInInspector] public Tail_BackGroundMusic backGroundAudioController;

    Vector2 vec1, vec2, vec3, vec4, vec5;

    public Text TalkText;
    public Text QuestText;
    enum TutorialStep
    {
        Stop = 0,
        Free = 50,
        End = 10,

    }
    // Start is called before the first frame update
    void Start()
    {
        try
        {
            GameObject go = GameObject.Find("TutorialSceneControl");
            tail_TutorialSceneControl = go.GetComponent<Tail_TutorialSceneController>();
        }
        catch
        {
            Debug.Log("Cannot Find TutorialSceneControl");
        }

        ForceMark1Pos = ForceMark1.GetComponent<RectTransform>();
        ForceMark2Pos = ForceMark2.GetComponent<RectTransform>();

        currentStep = (int)TutorialStep.Stop;
        ForceMark1.SetActive(false);
        ForceMark2.SetActive(false);
        TalkText.text = "";
        QuestText.text = "";
        monsterSpawner1 = GameObject.Find("MonsterSpawner1");
        monsterSpawner2 = GameObject.Find("MonsterSpawner2");
        monsterSpawner3 = GameObject.Find("MonsterSpawner3");
        GameObject backGroundAudio = GameObject.Find("BackGroundAudioController");
        backGroundAudioController = backGroundAudio.GetComponent<Tail_BackGroundMusic>();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentStep == (int)TutorialStep.Stop)
        {
            backGroundAudioController.PlaySound("MAIN2");
            player.attackDamage = 50;
            player.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
            player.GetComponent<Rigidbody2D>().drag = 10000;
            currentStep++;
        }
        else if (currentStep == 1)
        {
            if (!corRunning)
            {
                corRunning = true;
                StartCoroutine(Act1());
            }
            TalkPanel.SetActive(true);
            TutorialQuestPanel.SetActive(true);
            vec1 = new Vector2(-821, -173);
        }
        else if (currentStep == 2)
        {
            if (player.GetComponent<Rigidbody2D>().velocity.x * player.GetComponent<Rigidbody2D>().velocity.x
                + player.GetComponent<Rigidbody2D>().velocity.y * player.GetComponent<Rigidbody2D>().velocity.y > 1)
            {
                timer += Time.deltaTime;
            }
            if (timer > 2)
            {
                ForceMark1.SetActive(false);
                currentStep++;
                timer = 0;
            }
        }
        else if (currentStep == 3)
        {
            player.GetComponent<Rigidbody2D>().drag = 10000;
            if (!corRunning)
            {
                corRunning = true;
                StartCoroutine(Act2());
            }
        }
        else if (currentStep == 4)
        {
            monsterSpawner1.GetComponent<Tail_MonsterSpawner>().initialSpawnTimeVar = 1;
            player.GetComponent<Rigidbody2D>().drag = 0;
            currentStep++;
        }
        else if (currentStep == 5)
        {
            remainEnemyCount = objectManager.AwakeEnemyCntNum;
            if (remainEnemyCount > 0) // 적생성되면
            {
                DoAct3 = true;
            }
            if (DoAct3 && remainEnemyCount < 1) // 적처치시
            {
                if (!corRunning)
                {
                    corRunning = true;
                    player.GetComponent<Rigidbody2D>().drag = 10000;
                    StartCoroutine(Act3());
                }
            }
        }
        else if (currentStep == 6)
        {
            player.GetComponent<Rigidbody2D>().drag = 0;
            player.attackDamage = 0;
            monsterSpawner2.GetComponent<Tail_MonsterSpawner>().initialSpawnTimeVar = 1;
            currentStep++;
        }
        else if (currentStep == 7)
        {
            remainEnemyCount = objectManager.AwakeEnemyCntNum;
            if (remainEnemyCount > 0) // 적생성되면
            {
                DoAct4 = true;
            }
            if (DoAct4 && remainEnemyCount < 1) // 적처치시
            {
                if (!corRunning)
                {
                    corRunning = true;
                    ForceMark2.SetActive(false);
                    player.GetComponent<Rigidbody2D>().drag = 10000;
                    StartCoroutine(Act4());
                }

            }
        }
        else if (currentStep == 8)
        {
            monsterSpawner3.GetComponent<Tail_MonsterSpawner>().initialSpawnTimeVar = 1;
            currentStep++;
        }
        else if (currentStep == 9)
        {
            remainEnemyCount = objectManager.AwakeEnemyCntNum;
            if (remainEnemyCount > 0) // 적생성되면
            {
                DoAct5 = true;
            }
            if (DoAct5 && remainEnemyCount < 1) // 적처치시
            {
                if (!corRunning)
                {
                    ForceMark1.SetActive(false);
                    ForceMark2.SetActive(false);
                    corRunning = true;
                    player.GetComponent<Rigidbody2D>().drag = 10000;
                    StartCoroutine(FinalAct());
                }

            }
        }
        else if (currentStep == (int)TutorialStep.End)
        {
            SceneManager.LoadScene("[Tail]MainScene");
        }
    }
    IEnumerator Act1()
    {
        yield return new WaitForSeconds(3f);
        string m_text = "\"음? 신병인가?\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        m_text = "\"기본 교육을 해주지\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        m_text = "\"어디 한번 움직여봐라.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        string q_text = "화면 좌측 방향키로 움직여보세요.";
        for (int i = 0; i < q_text.Length; i++)
        {
            QuestText.text = q_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }

        player.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
        vec1 = new Vector2(-821, -173);
        player.GetComponent<Rigidbody2D>().drag = 0;
        ForceMark1.SetActive(true);
        ForceMark1Pos.anchoredPosition = vec1;

        currentStep++;
        corRunning = false;
        yield break;
    }

    IEnumerator Act2()
    {
        string q_text = "";
        QuestText.text = "";

        yield return new WaitForSeconds(0.5f);
        string m_text = "\"잘했다.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        m_text = "\"다음은 전투훈련이다.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(0.5f);
        m_text = "\"110mm 고폭탄을 지급해주지, 싸워봐라.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        q_text = " 적과 근접시 자동으로 공격을 합니다.\r\n\r\n적을 무찌르세요";
        for (int i = 0; i < q_text.Length; i++)
        {
            QuestText.text = q_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }
        currentStep++;
        corRunning = false;
        yield break;
    }

    IEnumerator Act3()
    {
        string q_text = "";
        QuestText.text = "";

        yield return new WaitForSeconds(0.5f);
        string m_text = "\"훌륭하다.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        m_text = "\"적을 무력화시키면 포로로 삼을 수 있다.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        Vector3 spawnPos = player.transform.position;
        GameObject PoolEnemy = Instantiate(Tail, spawnPos, transform.rotation);

        for (int i = 0; i < 4; i++)
        {
            spawnPos = new Vector3(spawnPos.x + UnityEngine.Random.Range(-2, 2), spawnPos.y + UnityEngine.Random.Range(-2, 2), spawnPos.z);
            PoolEnemy = Instantiate(Tail, spawnPos, transform.rotation);
            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(1f);
        m_text = "\"획득한 포로를 휘둘러 적을 처치해봐라.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        //yield return new WaitForSeconds(1f);
        //m_text = "\"빠르게 이동하면서 휘두르면 더욱 강한 공격이 된다.\"";
        //for (int i = 0; i < m_text.Length; i++)
        //{
        //    TalkText.text = m_text.Substring(0, i + 1);
        //    yield return new WaitForSeconds(0.05f);
        //}

        q_text = "꼬리를 휘둘러서 적을 무찌르세요,\r\n\r\n빠르게 휘두르면 더욱 강한 공격이 됩니다.";
        for (int i = 0; i < q_text.Length; i++)
        {
            QuestText.text = q_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }

        vec2 = new Vector2(800, 14);
        ForceMark2.SetActive(true);
        ForceMark2Pos.anchoredPosition = vec2;
        corRunning = false;
        currentStep++;
        yield break;
    }
    IEnumerator Act4()
    {
        string q_text = "";
        QuestText.text = "";

        yield return new WaitForSeconds(0.5f);

        string m_text = "\"포로가 최대가 되면 휘두르는 공격이 매우 강해진다.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(0.1f);

        Vector3 spawnPos = player.transform.position;
        GameObject PoolEnemy = Instantiate(Tail, spawnPos, transform.rotation);

        for (int i = 0; i < 8; i++)
        {
            //spawnPos = new Vector3(spawnPos.x + UnityEngine.Random.Range(-1, 1), spawnPos.y + UnityEngine.Random.Range(-1, 1), spawnPos.z);
            if (i < 4)
            {
                spawnPos = new Vector3(spawnPos.x + i * 0.2f - 0.4f, spawnPos.y + 0.2f, spawnPos.z);
            }
            else
            {
                spawnPos = new Vector3(spawnPos.x + (i - 4) * 0.2f - 0.4f, spawnPos.y - 0.2f, spawnPos.z);
            }
            PoolEnemy = Instantiate(Tail, spawnPos, transform.rotation);
            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(1f);

        m_text = "\"초과된 포로는 보급배낭에 저장하도록\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(0.5f);

        vec3 = new Vector2(797, -310);
        ForceMark1.SetActive(true);
        ForceMark1Pos.anchoredPosition = vec3;
        vec4 = new Vector2(958, 837);
        ForceMark2.SetActive(true);
        ForceMark2Pos.anchoredPosition = vec4;
        yield return new WaitForSeconds(0.5f);


        yield return new WaitForSeconds(1f);
        m_text = "\"마지막이다 강한적을 처치해보아라.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        q_text = "꼬리는 근접시 우측 GET 버튼으로 저장이 가능합니다.\r\n\r\n꼬리소모시 저장된 꼬리를 클릭하여 사용합니다.";
        for (int i = 0; i < q_text.Length; i++)
        {
            QuestText.text = q_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }


        player.GetComponent<Rigidbody2D>().drag = 0;

        currentStep++;
        corRunning = false;
        yield break;
    }

    IEnumerator FinalAct()
    {
        string q_text = "";
        QuestText.text = "";

        yield return new WaitForSeconds(0.5f);
        string m_text = "\"완벽하군!.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);
        m_text = "\"더이상 가르칠 건 없다, 가라.\"";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1f);

        m_text = "5초 후 튜토리얼을 종료합니다.";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        m_text = "튜토리얼을 종료합니다.";
        for (int i = 5; i > 0; i--)
        {
            TalkText.text = $"{i}초 후 {m_text}";
            yield return new WaitForSeconds(1f);
        }

        yield return new WaitForSeconds(0.1f);
        Tail_Scene0Control.ClearTutorial = true;
        PlayerPrefs.SetInt("Save_ClearTutorial", Convert.ToInt32(Tail_Scene0Control.ClearTutorial));
        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장


        yield return new WaitForSeconds(0.5f);
        currentStep = (int)TutorialStep.End;
        yield break;
    }
}
