using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Drawing;
using Color = UnityEngine.Color;
using System;

public class Tail_StorySceneController : MonoBehaviour
{


    public static Tail_StorySceneController tail_StorySceneController;
    public static Tail_StorySceneController GetInstance_SceneControl() { return tail_StorySceneController; } // 다른 매니저에서 Tail_SceneControl 불러오는 함수 

    public GameObject TalkPanel;    // 대화 상자
    public GameObject ForceMark1;   // UI 강조 마크
    public GameObject ForceMark2;
    RectTransform ForceMark1Pos;
    RectTransform ForceMark2Pos;
    int currentStep;
    float timer;
    bool corRunning;
    int remainEnemyCount;
    bool DoAct3;
    bool DoAct4;
    bool DoAct5;
    [HideInInspector] public Tail_BackGroundMusic backGroundAudioController;
    [HideInInspector] public Tail_AudioController audioController;
    public GameObject StoryImagePanel;
    public GameObject StoryImage1;
    public GameObject StoryImage2;
    public GameObject StoryImage3;
    bool isClickText;
    int textNum;
    public bool storyCensorship; // 스토리 순한맛 


    Vector2 vec1, vec2, vec3, vec4, vec5;

    public Text TalkText;
    enum StoryStep
    {
        Stop = 0,
        Free = 500,
        End = 1000,

    }
    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60; // 프레임 고정
        try
        {
            GameObject go = GameObject.Find("StorySceneControl");
            tail_StorySceneController = go.GetComponent<Tail_StorySceneController>();
        }
        catch
        {
            Debug.Log("Cannot Find StorySceneControl");
        }

        ForceMark1Pos = ForceMark1.GetComponent<RectTransform>();
        ForceMark2Pos = ForceMark2.GetComponent<RectTransform>();

        currentStep = (int)StoryStep.Stop;
        ForceMark1.SetActive(false);
        ForceMark2.SetActive(false);
        TalkText.text = "";
        GameObject backGroundAudio = GameObject.Find("BackGroundAudioController");
        backGroundAudioController = backGroundAudio.GetComponent<Tail_BackGroundMusic>();
        GameObject audio = GameObject.Find("AudioController");
        audioController = audio.GetComponent<Tail_AudioController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentStep == (int)StoryStep.Stop)
        {
            backGroundAudioController.PlaySound("STORY1");

            currentStep++;
        }
        else if (currentStep == 1)
        {
            if (!corRunning)
            {
                corRunning = true;
                StartCoroutine(Act1());
            }
        }
        else if (currentStep == 2)
        {
            if (!corRunning)
            {
                if (isClickText)
                {
                    isClickText = false;
                    corRunning = true;
                    StartCoroutine(StoryText(textNum));
                }
            }
        }
        else if (currentStep == 3)
        {
            if (!corRunning)
            {
                corRunning = true;
                StartCoroutine(MoveTutorial());
            }
        }
        else if (currentStep == 4)
        {

        }
        else if (currentStep == 5)
        {

        }
        else if (currentStep == 6)
        {

        }
        else if (currentStep == 7)
        {

        }
        else if (currentStep == 8)
        {
            currentStep++;
        }
        else if (currentStep == 9)
        {

        }
        else if (currentStep == (int)StoryStep.End)
        {
            SceneManager.LoadScene("[Tail]MainScene");
        }
    }

    IEnumerator StoryText(int Num)  // 스토리 진행, textNum으로 뭐나올지 조정
    {
        yield return new WaitForSeconds(0.5f);
        string m_text="";
        float aValue = 0;
        float bValue = 20;
        switch (Num)
        {
            case 1:
                if (!storyCensorship)
                {
                    m_text = "\"크아아아아앙!!!!!!!\"";
                }
                else
                {
                    m_text = "\"...................\"";
                }
                break;
            case 2:
                if (!storyCensorship)
                {
                    m_text = "슈퍼지구에서 투명 흑우가 울었다.";
                }
                else
                {
                    m_text = "\"...................\"";
                }
                aValue = 0;
                bValue = 20;
                StoryImage1.SetActive(true);
                StoryImage2.SetActive(true);
                yield return new WaitForSeconds(0.5f);
                for (int i = 0; i < 21; i++)
                {
                    aValue++;
                    StoryImage2.GetComponent<Image>().color = new Color(StoryImage2.GetComponent<Image>().color.r,
                    StoryImage2.GetComponent<Image>().color.g, StoryImage2.GetComponent<Image>().color.b, aValue * 0.05f);
                    bValue--;
                    StoryImage1.GetComponent<Image>().color = new Color(StoryImage1.GetComponent<Image>().color.r,
                    StoryImage1.GetComponent<Image>().color.g, StoryImage1.GetComponent<Image>().color.b, bValue * 0.05f);
                    yield return new WaitForSeconds(0.05f);
                }

                yield return new WaitForSeconds(1f);
                break;
            case 3:
                if (!storyCensorship)
                {
                    m_text = "\"하등한 생물들에게 민주주의를 전파한다.\"";
                }
                else
                {
                    m_text = "\"...................\"";
                }
                break;
            case 4:
                if (!storyCensorship)
                {
                    m_text = "\"크아아아아앙!!!!\"";
                }
                else
                {
                    m_text = "\"...................\"";
                }
                break;
            case 5:
                if (!storyCensorship)
                {
                    m_text = "투명 흑우는 우주로 떠났다.";
                }
                else
                {
                    m_text = "\"...................\"";
                }
                aValue = 0;
                bValue = 20;
                StoryImage2.SetActive(true);
                StoryImage3.SetActive(true);
                yield return new WaitForSeconds(0.5f);
                for (int i = 0; i < 21; i++)
                {
                    aValue++;
                    StoryImage3.GetComponent<Image>().color = new Color(StoryImage3.GetComponent<Image>().color.r,
                    StoryImage3.GetComponent<Image>().color.g, StoryImage3.GetComponent<Image>().color.b, aValue * 0.05f);
                    bValue--;
                    StoryImage2.GetComponent<Image>().color = new Color(StoryImage2.GetComponent<Image>().color.r,
                    StoryImage2.GetComponent<Image>().color.g, StoryImage2.GetComponent<Image>().color.b, bValue * 0.05f);
                    yield return new WaitForSeconds(0.05f);
                }              
                currentStep++;
                break;
            default: 
                break;
        }
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }
        textNum++;
        corRunning = false;
        yield break;
    }
    public void TextButtonClick()
    {
        isClickText = true;
        audioController.PlaySound("TEXTCLICK");
    }
    IEnumerator Act1()
    {

        float aValue = 0;
        float bValue = 20;
        StoryImagePanel.SetActive(true);
        StoryImage1.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        for (int i = 0; i < 21; i++)
        {
            aValue++;
            StoryImage1.GetComponent<Image>().color = new Color(StoryImage1.GetComponent<Image>().color.r,
            StoryImage1.GetComponent<Image>().color.g, StoryImage1.GetComponent<Image>().color.b, aValue * 0.05f);
            bValue--;
            StoryImagePanel.GetComponent<Image>().color = new Color(StoryImagePanel.GetComponent<Image>().color.r,
            StoryImagePanel.GetComponent<Image>().color.g, StoryImagePanel.GetComponent<Image>().color.b, bValue * 0.05f);
            yield return new WaitForSeconds(0.05f);
        }

        yield return new WaitForSeconds(1f);

        TalkPanel.SetActive(true);

        string m_text = "......................";
        for (int i = 0; i < m_text.Length; i++)
        {
            TalkText.text = m_text.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        yield return new WaitForSeconds(1f);
        textNum = 1;
        currentStep++;
        corRunning = false;
        yield break;
    }
    IEnumerator MoveTutorial()
    {

        float aValue = 0;
        float bValue = 30;
        StoryImage3.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        for (int i = 0; i < 21; i++)
        {
            bValue--;
            StoryImage3.GetComponent<Image>().color = new Color(StoryImage3.GetComponent<Image>().color.r,
            StoryImage3.GetComponent<Image>().color.g, StoryImage3.GetComponent<Image>().color.b, bValue * 0.05f);
            yield return new WaitForSeconds(0.05f);
        }
        audioController.PlaySound("SHOOTINGSTAR");
        yield return new WaitForSeconds(0.5f);
        corRunning = false;
        SceneManager.LoadScene("[Tail]TutorialScene");
        yield break;
    }

}
