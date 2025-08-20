using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tail_EnemyController : Tail_DamageController
{
    public enum NDamageColor
    {
        NDamage1 =50,
        NDamage2 =70,
    }
    public enum CDamageColor
    {
        CDamage1 = 100,
        CDamage2 = 200,
        CDamage3 = 500,
    }
    public Color C_Color1 = new Color(1, 0.8f, 0.4f);
    public Color C_Color2 = new Color(0.6f, 0.4f, 1);
    public Color C_Color3 = new Color(0.4f, 1, 1);
    public Color N_Color1 = new Color(0.8f, 0, 0);
    public Color N_Color2 = new Color(1, 1, 0.8f);

    public int CFontSize1 = 20;
    public int CFontSize2 = 26;
    public int CFontSize3 = 32;
    public int NFontSize1 = 12;
    public int NFontSize2 = 16;


    // 오브젝트 매니저 사용
    [HideInInspector] public Rigidbody2D rigid; // 적
    [HideInInspector] public CapsuleCollider2D collider;
    [HideInInspector] public SpriteRenderer sprite;
    [HideInInspector] public Tail_ObjectManager ObjectManager;

    public float speed; // 이동 속도
    public float EnemyHP; // 적 총 체력
    [HideInInspector] public float EnemyCurrentHp; //적 현재 체력
    public Slider enemyHpSlider; //적 체력바
    public float EnemyAtk; // 적 공격력
    public float EnemyCurrentDownGauge; //적 현재 다운게이지, 보스만 사용
    public float EnemyDownGaugeMax; // 적 다운게이지최대값, 보스만 사용
    public GameObject hudDamageText; //데미지 텍스트
    public GameObject hudDamageText2; //데미지 텍스트2
    public Transform hudPos; //데미지 텍스트 위치
    public Transform skillHudPos; //데미지 텍스트 위치

    public GameObject[] Tail; // 드랍용 꼬리 저장

    public int EnemyAtkGrade; // 적 공격 등급 (꼬리 탈락 갯수 연동 예정)
    [HideInInspector] public bool isDead; // 죽었을때 중복실행방지
    [HideInInspector] public bool TailHit;//꼬리에 맞았는지
    [HideInInspector] public bool PlayerHit;//플레이어에 충돌했는지
    [HideInInspector] public bool isKnockBack;//넉백중복방지
    [HideInInspector] public float posX, posY;   // 꼬리 충돌시 포지션 계산용
    public float knockBackPower;   // 넉백되는 정도 몹 별로 지정 (1~5)
    public bool isRevie; // 재생성되었는지

    public void Awake()
    {

    }
    public void Start()
    {

    }
    public void DeActive() //적비활성화함수 추후 수정
    {
        gameObject.SetActive(false);
    }
    public void StopMove() //움직임멈춤
    {
        rigid.constraints = RigidbodyConstraints2D.FreezePosition;
        //Invoke("ReMove", 10f);
    }
    public void ActiveHpSlider() //체력바활성함수
    {
        enemyHpSlider.gameObject.SetActive(true);
    }
    public void UnActiveHpSlider() //체력바비활성화함수
    {
        enemyHpSlider.gameObject.SetActive(false);
    }
    public void ReturnEnemyColor() //적 색깔 회복함수
    {
        sprite.color = new Color(1, 1, 1, 1);
    }
    public void Revive() //적 부활 함수
    {
        hp = EnemyHP;
        EnemyCurrentHp = EnemyHP;
        downGauge = EnemyDownGaugeMax;
        EnemyCurrentDownGauge = EnemyDownGaugeMax;
        gameObject.SetActive(true);
        sprite.flipY = false;
        sprite.color = new Color(1, 1, 1, 1);
        collider.enabled = true;
    }
    public void ReMove() //제거함수
    {
        rigid.constraints = RigidbodyConstraints2D.None;
        rigid.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public IEnumerator TailDrop(float dropPercent)
    {
        ObjectManager.AwakeEnemyCntNum--;
        float drop_var = Random.Range(1, 101);
        if (dropPercent == 0)
        {
            yield break;
        }
        if (drop_var <= dropPercent)
        {
            if (Tail[0] == null)
            {
                yield break;
            }
            else
            {
                yield return new WaitForSeconds(0.8f);
                int k;
                k = Random.Range(0, Tail.Length);
                GameObject PoolEnemy = Instantiate(Tail[k], gameObject.transform.position, transform.rotation);
            }
        }
        yield break;
    }
    public IEnumerator TailDropEnemy(float dropPercent, string tailName, Vector2 spawnPos)  // 적 처치시 적 형상의 꼬리 드롭  드롭퍼센트 와 꼬리 이름사용 꼬리 좌표
    {
        float drop_var = Random.Range(0, 101);
        if (drop_var <= dropPercent)
        {
            if (Tail[0] == null)
            {
                yield break;
            }
            else
            {
                yield return new WaitForSeconds(0.8f);
                GameObject dropTail = ObjectManager.MakeObject(tailName);
                dropTail.gameObject.transform.localPosition = spawnPos;
            }
        }
        yield break;
    }
    public IEnumerator KnockBack(float x, float y)  // 적 피격시 넉백처리 
    {
        isKnockBack = true;
        float knockBackTime = 0;
        if (PlayerHit)
        {
            while (knockBackTime <= 0.20f)
            {
                transform.Translate(Vector2.right * (Time.deltaTime) * knockBackPower * 1.5f * x);
                transform.Translate(Vector2.up * (Time.deltaTime) * knockBackPower * 1.5f * y);
                knockBackTime += Time.deltaTime;
                yield return null;
            }
        }
        else if (TailHit)
        {
            while (knockBackTime <= 0.3f)
            {
                transform.Translate(Vector2.right * (Time.deltaTime) * knockBackPower * 2.5f * x);
                transform.Translate(Vector2.up * (Time.deltaTime) * knockBackPower * 2.5f * y);
                knockBackTime += Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            while (knockBackTime <= 0.15f)
            {
                transform.Translate(Vector2.right * Time.deltaTime * knockBackPower * x);
                transform.Translate(Vector2.up * Time.deltaTime * knockBackPower * y);
                knockBackTime += Time.deltaTime;
                yield return null;
            }
        }
        PlayerHit = false;
        TailHit = false;
        isKnockBack = false;
        yield break;
    }
}