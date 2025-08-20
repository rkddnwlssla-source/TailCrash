using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class Tail_UIManager : MonoBehaviour
{
    Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();

    public static Tail_UIManager tail_UIManager;
    public static Tail_UIManager GetInstance_UIManager() { return tail_UIManager; } // 다른 매니저에서 UIManager 불러오는 함수 


    //enum Buttons
    //{

    //}

    // enum 작성하고 받아올때 !!!!! 내부 순서 중요 !!!!! -> 다른 클래스에서 사용시 UIMangaer에 입력후  필요한 enum 타입 전체!! 를 그대로 복붙 
    enum Texts
    {
        Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, comboText,
        AchiveText1, ClearStageAchiveText, ClearGameAchiveText, ClearCandyText, ClearCakeText,
        LoadingTipText, AwakeEnemyCntText, GetEnemyText
    }

    enum GameObjects
    {
        Panel1, Panel2, Panel3, GameClearPanel, Panel5, Panel6, comboPanel, TailSelectPanel,
        TailSlotPanel1, TailSlotPanel2, TailSlotPanel3, GameClearAchivePanel,PausePanel,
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
        TailActiveGaugeImageBig, TailActiveGaugeImageBig2,GetEnemyImage
    }
    enum Sliders
    {
        TailGagueSlider, TailDurationGagueSlider, LoadingSlider
    }

    private void Awake()   // 매니저에서 Bind() -> 사용할 클래스에서 Get()
    {
        //초기화

        GameObject go = GameObject.Find("Canvas");
        tail_UIManager = go.GetComponent<Tail_UIManager>();
        if (tail_UIManager == null)
        {
            Debug.Log("Cannot Find Canvas");        // hierarchy에  Canvas 중복된 네이밍 있나 꼭 확인
        }
        

        //Bind<Button>(typeof(Buttons));
        Bind<Text>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Image>(typeof(Images));
        Bind<Slider>(typeof(Sliders));
    }

    private void Start()
    {

    }

    public void Bind<T>(Type type) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(type);

        UnityEngine.Object[] objects = new UnityEngine.Object[names.Length];
        _objects.Add(typeof(T), objects);

        for(int i =0; i< names.Length; i++)
        {
            if (typeof(T) == typeof(GameObject))
            {
                objects[i] = Util.FindChild(gameObject, names[i], true);
            }
            else
            {
                objects[i] = Util.FindChild<T>(gameObject, names[i], true);
            }
            if (objects[i] == null)
            {
                Debug.Log($"Failed to bind({names[i]})");
            }
        }
    }

    public T Get<T>(int index) where T : UnityEngine.Object
    {
        UnityEngine.Object[] objects = null;
        if(_objects.TryGetValue(typeof(T),out objects) == false)
        {
            return null;
        }
        return objects[index] as T;
    }   
}
