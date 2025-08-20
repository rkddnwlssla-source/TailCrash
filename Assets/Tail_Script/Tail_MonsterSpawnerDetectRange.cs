using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Random = UnityEngine.Random;

public class Tail_MonsterSpawnerDetectRange : MonoBehaviour
{
    [HideInInspector] public Tail_ObjectManager objectManager;
    [HideInInspector] public Tail_GameManager gameManager;
    public GameObject[] Enemy;
    GameObject[] EnemyCost1 = new GameObject[10];
    GameObject[] EnemyCost2 = new GameObject[10];
    GameObject[] EnemyCost3 = new GameObject[10];
    GameObject[] newEnemyCost1;
    GameObject[] newEnemyCost2;
    GameObject[] newEnemyCost3;
    //public GameObject Boss;
    GameObject SpawnEffect;
    Transform EnemyPosition;
    public int SpawnCountMax;  // 한번에 생성할 몬스터 수
    [HideInInspector] public int SpawnCount;  // 몬스터 생성한 누적수
    //public int BossSpawnCount; // 누적생성이 BossCount만큼 되면 보스 생성
    Vector2 spawnPos;
    //public int EnemySpawnCountWithBoss; // 보스와 같이 생성될 몬스터수   0이면 보스만 등장


    [HideInInspector] public bool SpawnCommand;  // gamemanger에서 -> 임시로 수정, 매니저에서 안가져옴// 몬스터 생성하라고 받는 명령
    public float initialSpawnTime; // 초기스폰 딜레이시간
    public float initialSpawnTimeVar;

    //public static Tail_MonsterSpawner tail_MonsterSpawner;
    //public static Tail_MonsterSpawner GetInstance_MonsterSpawner() { return tail_MonsterSpawner; } // 다른 매니저에서 불러오는함수

    public bool isBoss;
    public bool poolingRandomFix;   //   등록된 몹중 랜덤으로 아무거나

    public Transform DetectBox;
    public Vector2 boxSize;
    int a, b, c;


    private void Awake()
    {
        //초기화 
        //GameObject go = GameObject.Find("MonsterSpawnerBox");
        //tail_MonsterSpawner = go.GetComponent<Tail_MonsterSpawner>();

        EnemyPosition = gameObject.transform;
        SpawnCommand = false;
        //if (Boss == null)               // public 으로 boss 안넣어주면 1번보스 나감
        //{
        //    Boss = Resources.Load<GameObject>("Tail_Prefab/Enemy_Boss1");
        //}
        SpawnEffect = Resources.Load<GameObject>("Tail_Prefab/SpawnEffect");
    }
    private void Start()
    {
        gameManager = Tail_GameManager.GetInstance_GameManager();
        objectManager = Tail_ObjectManager.GetInstance_ObjectManager();

        if (initialSpawnTime == 0) //스폰시간이 0이면(설정안해놓았을시 default)
        {
            initialSpawnTime = 3;
        }
        initialSpawnTimeVar = initialSpawnTime;

        for (int i = 0; i < Enemy.Length; i++)  // Tail을 cost 별로 저장
        {
            if (Enemy[i].GetComponent<Tail_EnemyData>().EnemyCost == 1)
            {
                EnemyCost1[a] = Enemy[i];
                a++;
            }
            else if (Enemy[i].GetComponent<Tail_EnemyData>().EnemyCost == 2)
            {
                EnemyCost2[b] = Enemy[i];
                b++;
            }
            else if (Enemy[i].GetComponent<Tail_EnemyData>().EnemyCost == 3)
            {
                EnemyCost3[c] = Enemy[i];
                c++;
            }
            else if (Enemy[i].GetComponent<Tail_EnemyData>().EnemyCost == 5)
            {
                isBoss = true;
            }
        }
        for (int i = 0; i < EnemyCost1.Length; i++)  // 각 TailCost 배열마다 null인 부분 삭제후 재저장
        {
            newEnemyCost1 = EnemyCost1.Where(num => num != null).ToArray();
        }
        for (int i = 0; i < EnemyCost2.Length; i++)
        {
            newEnemyCost2 = EnemyCost2.Where(num => num != null).ToArray();
        }
        for (int i = 0; i < EnemyCost3.Length; i++)
        {
            newEnemyCost3 = EnemyCost3.Where(num => num != null).ToArray();
        }

    }


    private void Update()
    {
        if (initialSpawnTimeVar >= 0)
        {
            initialSpawnTimeVar -= Time.deltaTime;
        }
        else
        {
            SpawnCommand = true;
        }


        if (SpawnCommand == true)
        {
            //if (SpawnCount < SpawnCountMax && gameManager.isBossSpawnOk == false)
            //{
            //    StartCoroutine(CreateNewObject());
            //}
            //if (gameManager.isBossSpawnOk == true && isBoss == true)
            //{
            //    StartCoroutine(CreateBossObject());
            //}
            Collider2D[] collider2D = Physics2D.OverlapBoxAll(DetectBox.position, boxSize, 0);
            foreach (Collider2D collider in collider2D)
            {
                if (collider.CompareTag("Player"))
                {

                    if (SpawnCount < SpawnCountMax && !isBoss)
                    {
                        if (poolingRandomFix)
                        {
                            StartCoroutine(CreateNewObjectFix());
                        }
                        else
                        {
                            StartCoroutine(CreateNewObject());
                        }
                    }



                    if (SpawnCount < SpawnCountMax && isBoss)
                    {
                        StartCoroutine(CreateBossObject());
                    }

                }
            }

            //if (SpawnCount >= BossSpawnCount && SpawnCount<=1000)       // SpawnCount 로 뭐 스폰할지 설정? 보스 스폰시 SpawnCount = 5555 설정
            //{
            //    StartCoroutine(CreateBossObject());
            //    if (EnemySpawnCountWithBoss >= 1)
            //    {
            //        StartCoroutine(CreateNewObjectWithBoss(EnemySpawnCountWithBoss));
            //    }
            //}
            //else if(SpawnCount< BossSpawnCount)
            //{
            //    StartCoroutine(CreateNewObject());
            //}
            //else if (SpawnCount > 1000)
            //{

            //}
        }
    }
    IEnumerator CreateNewObject()
    {

        GetRandomPosition();
        GameObject poolEffect = objectManager.MakeObject("spawnEffect");
        poolEffect.gameObject.transform.localPosition = spawnPos;

        //GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);         
        StartCoroutine(PoolEnemy(spawnPos));
        SpawnCount++;
        yield return new WaitForSeconds(0.1f);

        yield break;
    }
    IEnumerator CreateBossObject()
    {
        gameManager.isBossSpawnOk = false;
        spawnPos = EnemyPosition.position;


        GameObject poolEffect = objectManager.MakeObject("spawnEffect2");
        poolEffect.gameObject.transform.localPosition = spawnPos;

        //GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);         
        StartCoroutine(PoolBossOne(spawnPos));
        SpawnCount++;
        yield return new WaitForSeconds(0.1f);

        yield break;
    }
    IEnumerator CreateNewObjectFix()
    {

        GetRandomPosition();
        GameObject poolEffect = objectManager.MakeObject("spawnEffect");
        poolEffect.transform.position = spawnPos;
        //poolEffect.gameObject.transform.localPosition = spawnPos;

        //GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);         
        StartCoroutine(PoolEnemyNew(spawnPos));
        SpawnCount++;
        yield return new WaitForSeconds(0.1f);

        yield break;
    }
    //IEnumerator CreateBossObject()
    //{
    //    SpawnCount = 5555;
    //    yield return new WaitForSeconds(0.5f);
    //    for (int i = 0; i < 10; i++)
    //    {
    //        GetRandomPosition2();
    //        GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);
    //    }
    //    SpawnCount = 5555;
    //    StartCoroutine(PoolBoss(spawnPos));

    //    yield break;
    //}
    //IEnumerator CreateNewObjectWithBoss(int EnemySpawnCountWithBoss)
    //{
    //    SpawnCount = 5555;
    //    for (int i = 0; i < EnemySpawnCountWithBoss; i++)
    //    {
    //        GetRandomPosition();
    //        GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);
    //        StartCoroutine(PoolEnemy(spawnPos));
    //        yield return new WaitForSeconds(0.1f);
    //    }
    //    yield break;
    //}

    private Vector3 GetRandomPosition()
    {
        Vector2 basePosition = EnemyPosition.position;

        float posX = basePosition.x + Random.Range(-3, 3);
        float posY = basePosition.y + Random.Range(-3, 3);


        spawnPos = new Vector2(posX, posY);
        return spawnPos;
    }

    //private Vector3 GetRandomPosition2()
    //{
    //    Vector2 basePosition = EnemyPosition.position;

    //    float posX = basePosition.x + Random.Range(-2, 2);
    //    float posY = basePosition.y + Random.Range(-2, 2);


    //    spawnPos = new Vector2(posX, posY);
    //    return spawnPos;
    //}
    IEnumerator PoolEnemy(Vector2 spawnPos)
    {
        yield return new WaitForSeconds(1.5f);
        if (!isBoss)
        {
            int k;
            k = Random.Range(1, 101);
            if (k <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {
                k = Random.Range(0, newEnemyCost1.Length);
                if (newEnemyCost1.Length < 1)
                {
                    yield break;
                    //StartCoroutine(PoolEnemyFail(spawnPos));
                }
                else
                {
                    GameObject poolEnemy = objectManager.MakeObject("enemySmall");
                    poolEnemy.gameObject.transform.localPosition = spawnPos;
                    //GameObject PoolEnemy = Instantiate(newEnemyCost1[k], spawnPos, transform.rotation);
                    revive(poolEnemy);
                }
            }
            else if (k > 80 && k <= 95)
            {
                k = Random.Range(0, newEnemyCost2.Length);
                if (newEnemyCost2.Length < 1)
                {
                    yield break;
                    //StartCoroutine(PoolEnemyFail(spawnPos));
                }
                else
                {
                    GameObject poolEnemy = objectManager.MakeObject("enemyBig");
                    poolEnemy.gameObject.transform.localPosition = spawnPos;
                    //GameObject PoolEnemy = Instantiate(newEnemyCost2[k], spawnPos, transform.rotation);
                    revive(poolEnemy);
                }
            }
            else if (k > 95)
            {
                k = Random.Range(0, newEnemyCost3.Length);
                if (newEnemyCost3.Length < 1)
                {
                    yield break;
                    //StartCoroutine(PoolEnemyFail(spawnPos));
                }
                else
                {
                    GameObject poolEnemy = objectManager.MakeObject("enemyElite");
                    poolEnemy.gameObject.transform.localPosition = spawnPos;
                    //GameObject PoolEnemy = Instantiate(newEnemyCost3[k], spawnPos, transform.rotation);
                    revive(poolEnemy);
                }
            }
            yield break;

        }
        //else    // Boss 생성
        //{
        //    GameObject poolEnemy = objectManager.MakeObject("enemyBoss");
        //    poolEnemy.gameObject.transform.localPosition = spawnPos;
        //}
    }
    IEnumerator PoolEnemyNew(Vector2 spawnPos)
    {
        yield return new WaitForSeconds(1.5f);
        if (!isBoss)
        {
            int k;
            k = Random.Range(1, 101);
            if (k <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {

                GameObject poolEnemy = objectManager.MakeObject("enemySmall");
                poolEnemy.gameObject.transform.localPosition = spawnPos;
                //GameObject PoolEnemy = Instantiate(newEnemyCost1[k], spawnPos, transform.rotation);
                revive(poolEnemy);

            }
            else if (k > 80 && k <= 95)
            {
                GameObject poolEnemy = objectManager.MakeObject("enemyBig");
                poolEnemy.gameObject.transform.localPosition = spawnPos;
                //GameObject PoolEnemy = Instantiate(newEnemyCost2[k], spawnPos, transform.rotation);
                revive(poolEnemy);

            }
            else if (k > 95)
            {
                GameObject poolEnemy = objectManager.MakeObject("enemyElite");
                poolEnemy.gameObject.transform.localPosition = spawnPos;
                //GameObject PoolEnemy = Instantiate(newEnemyCost3[k], spawnPos, transform.rotation);
                revive(poolEnemy);

            }
            yield break;

        }
        //else    // Boss 생성
        //{
        //    GameObject poolEnemy = objectManager.MakeObject("enemyBoss");
        //    poolEnemy.gameObject.transform.localPosition = spawnPos;
        //}
    }
    void revive(GameObject gameObejct)
    {
        gameObejct.GetComponent<Tail_EnemyController>().collider.enabled = true;
        gameObejct.GetComponent<Tail_EnemyController>().sprite.flipY = false;
        gameObejct.GetComponent<Tail_EnemyController>().sprite.color = new Color(1, 1, 1, 1);
        gameObejct.GetComponent<Tail_EnemyController>().isRevie = true;
        gameObejct.GetComponent<Tail_EnemyController>().ActiveHpSlider();
        gameObejct.GetComponent<Tail_EnemyController>().ReMove();
    }
    IEnumerator PoolBossEnemy(Vector2 spawnPos)
    {
        yield return new WaitForSeconds(3f);

        // Boss 생성

        GameObject poolEnemy = objectManager.MakeObject("enemyBoss");
        poolEnemy.gameObject.transform.localPosition = spawnPos;
        yield break;
    }

    IEnumerator PoolBossOne(Vector2 spawnPos)
    {
        yield return new WaitForSeconds(3f);
        GameObject poolEnemy;
        // Boss 생성
        for (int i = 0; i < Enemy.Length; i++)
        {
            if (Enemy[i].name == "Enemy_Boss1_1")
            {
                poolEnemy = objectManager.MakeObject("enemyBoss1_1");
            }
            else if (Enemy[i].name == "Enemy_Boss1_2")
            {
                poolEnemy = objectManager.MakeObject("enemyBoss1_2");
            }
            else if (Enemy[i].name == "Enemy_Boss1_3")
            {
                poolEnemy = objectManager.MakeObject("enemyBoss1_3");
            }
            else
            {
                break;
            }
            poolEnemy.gameObject.transform.localPosition = spawnPos;
            yield break;
        }
    }

    //IEnumerator PoolBoss(Vector2 spawnPos)
    //{
    //    yield return new WaitForSeconds(3f);
    //    GameObject PoolEnemy = Instantiate(Boss, spawnPos, transform.rotation);
    //    yield break;
    //}
    //IEnumerator PoolEnemyFail(Vector2 spawnPos)
    //{
    //    int k;
    //    k = Random.Range(1, 101);
    //    if (k <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
    //    {
    //        k = Random.Range(0, newEnemyCost1.Length);
    //        if (newEnemyCost1.Length < 1)
    //        {
    //            StartCoroutine(PoolEnemyFail(spawnPos));
    //        }
    //        else
    //        {
    //            GameObject PoolEnemy = Instantiate(newEnemyCost1[k], spawnPos, transform.rotation);
    //        }
    //    }
    //    else if (k > 80 && k <= 95)
    //    {
    //        k = Random.Range(0, newEnemyCost2.Length);
    //        if (newEnemyCost2.Length < 1)
    //        {
    //            StartCoroutine(PoolEnemyFail(spawnPos));
    //        }
    //        else
    //        {
    //            GameObject PoolEnemy = Instantiate(newEnemyCost2[k], spawnPos, transform.rotation);
    //        }
    //    }
    //    else if (k > 95)
    //    {
    //        k = Random.Range(0, newEnemyCost3.Length);
    //        if (newEnemyCost3.Length < 1)
    //        {
    //            StartCoroutine(PoolEnemyFail(spawnPos));
    //        }
    //        else
    //        {
    //            GameObject PoolEnemy = Instantiate(newEnemyCost3[k], spawnPos, transform.rotation);
    //        }
    //    }
    //    yield break;
    //}
}

