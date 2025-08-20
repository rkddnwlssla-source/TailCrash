using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_ObjectManager : MonoBehaviour
{
    public static Tail_ObjectManager tail_ObjectManager;
    public static Tail_ObjectManager GetInstance_ObjectManager() { return tail_ObjectManager; } // 다른 매니저에서 불러오는함수

    /// <summary>
    /// 사용할 게임 오브젝트 프리팹
    /// </summary>
    public GameObject enemySmall_Prefab;
    public GameObject enemyBig_Prefab;
    public GameObject enemyElite_Prefab;
    public GameObject enemyBoss1_1_Prefab;
    public GameObject enemyBoss1_2_Prefab;
    public GameObject enemyBoss1_3_Prefab;

    public GameObject enemySmallTail_Prefab;
    public GameObject enemyBigTail_Prefab;
    public GameObject enemyEliteTail_Prefab;

    public GameObject itemA_Prefab;

    public GameObject playerBulletA_Prefab;
    public GameObject playerBulletB_Prefab;

    public GameObject spawnEffect_Prefab;
    public GameObject spawnEffect2_Prefab;
    public GameObject bossShockWave_Prefab;
    public GameObject hitZoneEffect_Prefab;
    public GameObject hitZoneEffectHalf_Prefab;
    public GameObject hitZoneEffectQuarterSmall_Prefab;
    public GameObject hitZoneEffectQuarterBig_Prefab;

    public GameObject N_DMGText_Prefab;
    public GameObject C_DMGText_Prefab;

    /// <summary>
    /// 실제 불러올 배열들, 위의 프리팹과 네이밍 동일하게
    /// </summary>
    GameObject[] enemySmall;
    GameObject[] enemyBig;
    GameObject[] enemyElite;
    GameObject[] enemyBoss1_1;
    GameObject[] enemyBoss1_2;
    GameObject[] enemyBoss1_3;
 
    GameObject[] enemySmallTail;
    GameObject[] enemyBigTail;
    GameObject[] enemyEliteTail;

    GameObject[] itemA;

    GameObject[] playerBulletA;
    GameObject[] playerBulletB;

    GameObject[] spawnEffect;
    GameObject[] spawnEffect2;
    GameObject[] bossShockWave;
    GameObject[] hitZoneEffect;
    GameObject[] hitZoneEffectHalf;
    GameObject[] hitZoneEffectQuarterSmall;
    GameObject[] hitZoneEffectQuarterBig;

    GameObject[] targetPool;
    GameObject[] N_DMGText;
    GameObject[] C_DMGText;

    /// <summary>
    /// ETC 
    /// </summary>
    [HideInInspector]public int AwakeEnemyCntNum; // 현재 필드에 있는 적수 


    private void Awake()
    {
        enemySmall = new GameObject[50];
        enemyBig = new GameObject[30];
        enemyElite = new GameObject[20];
        enemyBoss1_1 = new GameObject[2];
        enemyBoss1_2 = new GameObject[2];
        enemyBoss1_3 = new GameObject[2];

        enemySmallTail = new GameObject[40];
        enemyBigTail = new GameObject[20];
        enemyEliteTail = new GameObject[15];

        itemA = new GameObject[10];

        playerBulletA = new GameObject[50];
        playerBulletB = new GameObject[50];

        spawnEffect = new GameObject[60];
        spawnEffect2 = new GameObject[3];
        bossShockWave = new GameObject[3];
        hitZoneEffect = new GameObject[20];
        hitZoneEffectHalf = new GameObject[20];
        hitZoneEffectQuarterSmall = new GameObject[20];
        hitZoneEffectQuarterBig = new GameObject[20];

        N_DMGText = new GameObject[50];
        C_DMGText = new GameObject[30];


        Generate();

        try
        {
            GameObject go = GameObject.Find("ObjectManager");
            tail_ObjectManager = go.GetComponent<Tail_ObjectManager>();
        }
        catch
        {
            Debug.Log("CannotFind ObjectManager");
        }


        AwakeEnemyCntNum = 0;
    }

    void Generate()
    {
        for (int i = 0; i < enemySmall.Length; i++)
        {
            if (enemySmall_Prefab == null)
            {
                break;
            }
            enemySmall[i] = Instantiate(enemySmall_Prefab);
            enemySmall[i].SetActive(false);
        }
        for (int i = 0; i < enemyBig.Length; i++)
        {
            if (enemyBig_Prefab == null)
            {
                break;
            }
            enemyBig[i] = Instantiate(enemyBig_Prefab);
            enemyBig[i].SetActive(false);
        }
        for (int i = 0; i < enemyElite.Length; i++)
        {
            if (enemyElite_Prefab == null)
            {
                break;
            }
            enemyElite[i] = Instantiate(enemyElite_Prefab);
            enemyElite[i].SetActive(false);
        }
        for (int i = 0; i < enemyBoss1_1.Length; i++)
        {
            if (enemyBoss1_1_Prefab == null)
            {
                break;
            }
            enemyBoss1_1[i] = Instantiate(enemyBoss1_1_Prefab);
            enemyBoss1_1[i].SetActive(false);
        }
        for (int i = 0; i < enemyBoss1_2.Length; i++)
        {
            if (enemyBoss1_2_Prefab == null)
            {
                break;
            }
            enemyBoss1_2[i] = Instantiate(enemyBoss1_2_Prefab);
            enemyBoss1_2[i].SetActive(false);
        }
        for (int i = 0; i < enemyBoss1_3.Length; i++)
        {
            if (enemyBoss1_3_Prefab == null)
            {
                break;
            }
            enemyBoss1_3[i] = Instantiate(enemyBoss1_3_Prefab);
            enemyBoss1_3[i].SetActive(false);
        }
        for (int i = 0; i < enemySmallTail.Length; i++)
        {
            if (enemySmallTail_Prefab == null)
            {
                break;
            }
            enemySmallTail[i] = Instantiate(enemySmallTail_Prefab);
            enemySmallTail[i].SetActive(false);
        }
        for (int i = 0; i < enemyBigTail.Length; i++)
        {
            if (enemyBigTail_Prefab == null)
            {
                break;
            }
            enemyBigTail[i] = Instantiate(enemyBigTail_Prefab);
            enemyBigTail[i].SetActive(false);
        }
        for (int i = 0; i < enemyEliteTail.Length; i++)
        {
            if (enemyEliteTail_Prefab == null)
            {
                break;
            }
            enemyEliteTail[i] = Instantiate(enemyEliteTail_Prefab);
            enemyEliteTail[i].SetActive(false);
        }
        for (int i = 0; i < itemA.Length; i++)
        {
            if (itemA_Prefab == null)
            {
                break;
            }
            itemA[i] = Instantiate(itemA_Prefab);
            itemA[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletA.Length; i++)
        {
            if (playerBulletA_Prefab == null)
            {
                break;
            }
            playerBulletA[i] = Instantiate(playerBulletA_Prefab);
            playerBulletA[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletB.Length; i++)
        {
            if (playerBulletB_Prefab == null)
            {
                break;
            }
            playerBulletB[i] = Instantiate(playerBulletB_Prefab);
            playerBulletB[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletB.Length; i++)
        {
            if (playerBulletB_Prefab == null)
            {
                break;
            }
            playerBulletB[i] = Instantiate(playerBulletB_Prefab);
            playerBulletB[i].SetActive(false);
        }
        for (int i = 0; i < spawnEffect.Length; i++)
        {
            if (spawnEffect_Prefab == null)
            {
                break;
            }
            spawnEffect[i] = Instantiate(spawnEffect_Prefab);
            spawnEffect[i].SetActive(false);
        }
        for (int i = 0; i < spawnEffect2.Length; i++)
        {
            if (spawnEffect2_Prefab == null)
            {
                break;
            }
            spawnEffect2[i] = Instantiate(spawnEffect2_Prefab);
            spawnEffect2[i].SetActive(false);
        }
        for (int i = 0; i < bossShockWave.Length; i++)
        {
            if (bossShockWave_Prefab == null)
            {
                break;
            }
            bossShockWave[i] = Instantiate(bossShockWave_Prefab);
            bossShockWave[i].SetActive(false);
        }
        for (int i = 0; i < hitZoneEffect.Length; i++)
        {
            if (hitZoneEffect_Prefab == null)
            {
                break;
            }
            hitZoneEffect[i] = Instantiate(hitZoneEffect_Prefab);
            hitZoneEffect[i].SetActive(false);
        }
        for (int i = 0; i < hitZoneEffectHalf.Length; i++)
        {
            if (hitZoneEffectHalf_Prefab == null)
            {
                break;
            }
            hitZoneEffectHalf[i] = Instantiate(hitZoneEffectHalf_Prefab);
            hitZoneEffectHalf[i].SetActive(false);
        }
        for (int i = 0; i < hitZoneEffectQuarterSmall.Length; i++)
        {
            if (hitZoneEffectQuarterSmall_Prefab == null)
            {
                break;
            }
            hitZoneEffectQuarterSmall[i] = Instantiate(hitZoneEffectQuarterSmall_Prefab);
            hitZoneEffectQuarterSmall[i].SetActive(false);
        }
        for (int i = 0; i < hitZoneEffectQuarterBig.Length; i++)
        {
            if (hitZoneEffectQuarterBig_Prefab == null)
            {
                break;
            }
            hitZoneEffectQuarterBig[i] = Instantiate(hitZoneEffectQuarterBig_Prefab);
            hitZoneEffectQuarterBig[i].SetActive(false);
        }
        for (int i = 0; i < N_DMGText.Length; i++)
        {
            if (N_DMGText_Prefab == null)
            {
                break;
            }
            N_DMGText[i] = Instantiate(N_DMGText_Prefab);
            N_DMGText[i].SetActive(false);
        }
        for (int i = 0; i < C_DMGText.Length; i++)
        {
            if (C_DMGText_Prefab == null)
            {
                break;
            }
            C_DMGText[i] = Instantiate(C_DMGText_Prefab);
            C_DMGText[i].SetActive(false);
        }
    }
    public GameObject MakeObject(string type)
    {
       
        switch (type)
        {
            case "enemySmall":
                targetPool = enemySmall;
                AwakeEnemyCntNum++;
                break;
            case "enemyBig":
                targetPool = enemyBig;
                AwakeEnemyCntNum++;
                break;
            case "enemyElite":
                targetPool = enemyElite;
                AwakeEnemyCntNum++;
                break;
            case "enemyBoss1_1":
                targetPool = enemyBoss1_1;
                break;
            case "enemyBoss1_2":
                targetPool = enemyBoss1_2;
                break;
            case "enemyBoss1_3":
                targetPool = enemyBoss1_3;
                break;
            case "enemySmallTail":
                targetPool = enemySmallTail;               
                break;
            case "enemyBigTail":
                targetPool = enemyBigTail;
                break;
            case "enemyEliteTail":
                targetPool = enemyEliteTail;
                break;
            case "itemA":
                targetPool = itemA;
                break;
            case "playerBulletA":
                targetPool = playerBulletA;
                break;
            case "playerBulletB":
                targetPool = playerBulletB;
                break;
            case "spawnEffect":
                targetPool = spawnEffect;
                break;
            case "spawnEffect2":
                targetPool = spawnEffect2;
                break;
            case "bossShockWave":
                targetPool = bossShockWave;
                break;
            case "hitZoneEffect":
                targetPool = hitZoneEffect;
                break;
            case "hitZoneEffectHalf":
                targetPool = hitZoneEffectHalf;
                break;
            case "hitZoneEffectQuarterSmall":
                targetPool = hitZoneEffectQuarterSmall;
                break;
            case "hitZoneEffectQuarterBig":
                targetPool = hitZoneEffectQuarterBig;
                break;
            case "N_DMGText":
                targetPool = N_DMGText;
                break;
            case "C_DMGText":
                targetPool = C_DMGText;
                break;
            default:
                break;
        }
        for (int i =0; i< targetPool.Length; i++)
        {
            if (!targetPool[i].activeSelf)
            {
                targetPool[i].SetActive(true);
                return targetPool[i];
            }
        }
        return null;
    }
}
