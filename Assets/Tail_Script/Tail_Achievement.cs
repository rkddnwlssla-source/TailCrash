using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 일단 업적 갯수 50개로 세팅, 50개 이상으로 늘리려면 GameManager에서 public bool[] isInGameAchivement = new bool[50] 이부분
// 50이상으로 맞추어주고 StageClear() 의 for문 안에서도 50이상으로  동일한 값 맞춰줘야됨

public enum AchiveNum       // 현재 업적수(for문 이용하기위한)  --> 50 으로 일단 설정, 차후 늘어날시 값 수정
{
    AchiveNum=50
}
public enum Tail_Achivement_Kill  // 나중에 값 한번에 바꾸기 쉽게 enum형으로 변경
{
    Kill_num0 = 5,
    Kill_num1 = 10,
    Kill_num2 = 15,
    Kill_num3 = 20,
    Kill_num4 = 25
}
public enum Tail_Achivement_TailGet  
{
    TailGet_num0 = 5,
    TailGet_num1 = 10,
    TailGet_num2 = 15,
    TailGet_num3 = 20,
    TailGet_num4 = 25
}
public enum Tail_Achivement_EliteKill
{
    EliteKill_num0 = 1,
    EliteKill_num1 = 2,
    EliteKill_num2 = 3,
    EliteKill_num3 = 4,
    EliteKill_num4 = 5
}
public enum Tail_Achivement_TotalDMG
{
    TotalDMG_num0 = 1000,
    TotalDMG_num1 = 5000,
    TotalDMG_num2 = 10000,
    TotalDMG_num3 = 50000,
    TotalDMG_num4 = 100000
}
public enum Tail_Achivement_MaxDMG
{
    MaxDMG_num0 = 500,
    MaxDMG_num1 = 1000,
    MaxDMG_num2 = 5000,
    MaxDMG_num3 = 10000,
    MaxDMG_num4 = 50000
}

///////////////////////////  한번 획득 가능한 업적
public enum Total_Achivement_AcummulDMG
{
    AcummulDMG_num0 = 5000,
    AcummulDMG_num1 = 50000,
    AcummulDMG_num2 = 300000,
    AcummulDMG_num3 = 1000000,
    AcummulDMG_num4 = 10000000
}
public enum Total_Achivement_MaxDMG
{
    TotalMaxDMG_num0 = 1000,
    TotalMaxDMG_num1 = 2000,
    TotalMaxDMG_num2 = 5000,
    TotalMaxDMG_num3 = 10000,
    TotalMaxDMG_num4 = 20000
}
public enum Total_Achivement_Kill
{
    TotalKill_num0 = 50,
    TotalKill_num1 = 100,
    TotalKill_num2 = 500,
    TotalKill_num3 = 1000,
    TotalKill_num4 = 5000
}


public class Tail_Achievement : MonoBehaviour
{
    public Dictionary<int,string> inGameAchivement = new Dictionary<int, string>(); // 스테이지 플레이시 스테이지 마다 반복 획득 가능한 업적
    public Dictionary<int ,string> totalAchivement = new Dictionary<int, string>(); // 게임 전체에서 한번 획득 가능한 업적


    private void Awake()
    {
        inGameAchivement.Add(0, "5_KILL");          // 5킬 달성시 획득 업적
        inGameAchivement.Add(1, "10_KILL");
        inGameAchivement.Add(2, "15_KILL");
        inGameAchivement.Add(3, "20_KILL");
        inGameAchivement.Add(4, "25_KILL");
        inGameAchivement.Add(10, "5_TAILGET");        // 꼬리 5개 획득시
        inGameAchivement.Add(11, "10_TAILGET");
        inGameAchivement.Add(12, "15_TAILGET");
        inGameAchivement.Add(13, "20_TAILGET");
        inGameAchivement.Add(14, "25_TAILGET");
        inGameAchivement.Add(21, "1_ELITEKILL");      // 정예몹 처치시
        inGameAchivement.Add(22, "2_ELITEKILL");
        inGameAchivement.Add(23, "3_ELITEKILL");
        inGameAchivement.Add(24, "4_ELITEKILL");
        inGameAchivement.Add(25, "5_ELITEKILL");
        inGameAchivement.Add(30, "1000_TotalDMG");         // 누적 데미지
        inGameAchivement.Add(31, "5000_TotalDMG");
        inGameAchivement.Add(32, "10000_TotalDMG");
        inGameAchivement.Add(33, "50000_TotalDMG");
        inGameAchivement.Add(34, "100000_TotalDMG");
        inGameAchivement.Add(40, "500_MaxDMG");         // 최대 데미지
        inGameAchivement.Add(41, "1000_MaxDMG");
        inGameAchivement.Add(42, "5000_MaxDMG");
        inGameAchivement.Add(43, "10000_MaxDMG");
        inGameAchivement.Add(44, "50000_MaxDMG");


        totalAchivement.Add(0, "누적데미지 5000_최초 달성!");
        totalAchivement.Add(1, "누적데미지 50000_최초 달성!");
        totalAchivement.Add(2, "누적데미지 300000_최초 달성!");
        totalAchivement.Add(3, "누적데미지 1000000_최초 달성!");
        totalAchivement.Add(4, "누적데미지 10000000_최초 달성!");
        totalAchivement.Add(10, "최대데미지 1000_최초 달성!");
        totalAchivement.Add(11, "최대데미지 2000_최초 달성!");
        totalAchivement.Add(12, "최대데미지 5000_최초 달성!");
        totalAchivement.Add(13, "최대데미지 10000_최초 달성!");
        totalAchivement.Add(14, "최대데미지 20000_최초 달성!");
        totalAchivement.Add(20, "누적킬수 50_최초 달성!");
        totalAchivement.Add(21, "누적킬수 100_최초 달성!");
        totalAchivement.Add(22, "누적킬수 500_최초 달성!");
        totalAchivement.Add(23, "누적킬수 1000_최초 달성!");
        totalAchivement.Add(24, "누적킬수 5000_최초 달성!");
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }



}
