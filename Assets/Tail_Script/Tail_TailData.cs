using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TailDurationStart //  꼬리 지속시간 시작되는 꼬리수
{
    tailDurationStartCount = 8 
}
public enum TailDuration //  꼬리수의 따른 꼬리 지속시간
{
    tailDuration1 = 15, tailDuration2 = 10,
    tailDuration3 = 5, tailDuration4 = 3,
    tailDuration5 = 3, tailDuration6 = 3,
    tailDuration7 = 3, tailDuration8 = 3,
    tailDuration9 = 3, tailDuration10 = 3,
    tailDuration11 = 3, tailDuration12 = 3,
    tailDuration13 = 3, tailDuration14 = 3,
    tailDuration15 = 3, tailDuration16 = 3,
    tailDuration17 = 3, tailDuration18 = 3,
    tailDuration19 = 3, tailDuration20 = 3,
    tailDuration21 = 3, tailDuration22 = 3,
    tailDuration23 = 3, tailDuration24 = 3,
    tailDuration25 = 3, tailDuration26 = 3,
    tailDuration27 = 3, tailDuration28 = 3,
    tailDuration29 = 3, tailDuration30 = 3,
}


public class Tail_TailData : MonoBehaviour
{
    public int tailNumber;
    public int tailCost;
    public int headEnhance_var;
    public int tailEnhance_var;
    public int speedEnhance_A;
    public int speedEnhance_B;
    public int speedEnhance_C;
    public string tailName; // 꼬리 획득시 ObjectManager 통해 명칭으로 풀링할 예정 풀링할 네임과 동일하게 설정
}
