using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BonusNum
{
    BonusNum = 200  //  보너스,해금효과 갯수 설정
}

public class Tail_DataBox : MonoBehaviour           //  게임내에서 변하지 않는 값 설정용
{
    public static Tail_DataBox tail_DataBox;
    public static Tail_DataBox GetInstance_DataManager() { return tail_DataBox; } // 다른 매니저에서 tail_DataBox 불러오는 함수 

    public static int initialTailSpawnCNT ;  // 초기 꼬리 생성수 (3)
    public static int initialRouletteCNT ;  // 초기 꼬리 룰렛 수 (0)

    public Dictionary<int, string> StoreCandyIDString = new Dictionary<int, string>();   // 상점? 에서 ID와 명칭 정하는 DIc
    public Dictionary<int, string> StoreCakeIDString = new Dictionary<int, string>();   // 상점? 일회업적용 에서 ID 명칭 정하는 DIc
    public Dictionary<int, int> StoreCandyIDPrice = new Dictionary<int, int>();   // 상점? 에서 ID와 해당되는 가격
    public Dictionary<int, int> StoreCakeIDPrice = new Dictionary<int, int>();   // 상점? 일회업적용 에서 ID 와 해당되는 가격
    public Dictionary<string, int> StoreBonusIntString = new Dictionary<string, int>(); // Bonus 효과를 매칭시키기 위한 int값과 명칭
    // Start is called before the first frame update
    private void Awake()
    {
        GameObject go = GameObject.Find("DataBox");
        tail_DataBox = go.GetComponent<Tail_DataBox>();
        if (tail_DataBox == null)
        {
            Debug.Log("Cannot Find DataBox");
        }
    }
    void Start()
    {
        // 상점에서 쓰일 ID 와 해당 Bonus명칭        !!!Scene0canvas 안에 버튼 찾아서 id 넣어줘야됨!!!
        StoreCandyIDString.Add(1000, "InitalTailBonus_1"); //  캔디는 1000부터
        StoreCandyIDPrice.Add(1000, 10); // ID 1000에 해당하는 캔디 가격
        StoreCandyIDString.Add(1001, "InitalTailBonus_2");
        StoreCandyIDPrice.Add(1001, 20); 
        StoreCandyIDString.Add(1002, "initialRouletteBonus");
        StoreCandyIDPrice.Add(1002, 25);

        //케잌은 1100부터
        StoreCakeIDString.Add(1100, "DashUnlock"); 
        StoreCakeIDPrice.Add(1100, 1);
        StoreCakeIDString.Add(1101, "TailChargeAttackUnlock");
        StoreCakeIDPrice.Add(1101, 3);
        StoreCakeIDString.Add(1102, "StackAttackUnlock");
        StoreCakeIDPrice.Add(1102, 3);



        //  Bonus, 해금효과                             //TailGameManger에서  CheckisTotalGameBonus[] 과 매칭시켜줄 int 값 ,  Scene0Control 에서 StoreBonusEffectOn()에서 효과 활성화
        StoreBonusIntString.Add("InitalTailBonus_1",0);     // 시작시 꼬리 갯수 +1
        StoreBonusIntString.Add("InitalTailBonus_2",1);     // 시작시 꼬리 갯수 +1
        StoreBonusIntString.Add("initialRouletteBonus", 2);     // 초기 꼬리 룰렛수 +1

        // 한정은 100부터
        StoreBonusIntString.Add("DashUnlock", 100);             //대쉬 해금
        StoreBonusIntString.Add("TailChargeAttackUnlock", 101); // 꼬리차지공격(2번째 공격) 해금
        StoreBonusIntString.Add("StackAttackUnlock", 102); // 꼬리 데미지 증가시키는 머리스택공격 해금

        // 특성
    }

}
