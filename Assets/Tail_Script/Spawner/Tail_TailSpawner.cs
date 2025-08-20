using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

public class Tail_TailSpawner : MonoBehaviour
{
    public GameObject[] Tail;  // 스폰시킬 모든 꼬리 prefab
    GameObject[] TailCost1 = new GameObject[10];
    GameObject[] TailCost2 = new GameObject[10];
    GameObject[] TailCost3 = new GameObject[10];
    public GameObject[] newTailCost1;
    public GameObject[] newTailCost2;
    public GameObject[] newTailCost3;
    Transform TailPosition;
    public int SpawnCountMax;  // 처음부터끝까지 최대생성 갯수
    int SpawnCount;
    public float initialSpawnDelay;  // 시작후 생성되는 초기 딜레이
    public float spawnDelay;   // 생성후 다음 생성까지 딜레이
    public float initialSpawnCount;  //초기 바로 생성되는 꼬리갯수
    Vector2 spawnPos;
    int var;
    int i;
    int a,b,c;

    public static Tail_TailSpawner tail_TailSpawner;
    public static Tail_TailSpawner GetInstance_Tail_TailSpawner() { return tail_TailSpawner; } // 다른 매니저에서 불러오는 함수 

    private void Awake()
    {
        GameObject go = GameObject.Find("TailSpawner");
        tail_TailSpawner = go.GetComponent<Tail_TailSpawner>();

        SpawnCount = 0;
        var = 1;
        i = 0;
        a = 0; b = 0; c = 0;
        TailPosition = gameObject.transform;

        for (int i = 0; i < Tail.Length; i++)  // Tail을 cost 별로 저장
        {
            if (Tail[i].GetComponent<Tail_TailData>().tailCost == 1)
            {
                TailCost1[a] = Tail[i];
                a++;
            }
            else if (Tail[i].GetComponent<Tail_TailData>().tailCost == 2)
            {
                TailCost2[b] = Tail[i];
                b++;
            }
            else if (Tail[i].GetComponent<Tail_TailData>().tailCost == 3)
            {
                TailCost3[c] = Tail[i];
                c++;
            }
        }

        for (int i = 0; i < TailCost1.Length; i++)  // 각 TailCost 배열마다 null인 부분 삭제후 재저장
        {
            newTailCost1 = TailCost1.Where(num => num != null).ToArray();
        }
        for (int i = 0; i < TailCost2.Length; i++)
        {
            newTailCost2 = TailCost2.Where(num => num != null).ToArray();
        }
        for (int i = 0; i < TailCost3.Length; i++)
        {
            newTailCost3 = TailCost3.Where(num => num != null).ToArray();
        }

        if(initialSpawnCount == 0)
        {
            initialSpawnCount = Tail_DataBox.initialTailSpawnCNT;   // initialSpawnCount 값이 미지정이면 Tail_DataBox에 있는값로 대체 (미지정이 디폴트로 할 예정, 지정은 실험용으로)
        }

    }

    void Start()
    {       
        StartCoroutine(CreateInitialObject());
    }
    private void Update()
    {
        if (initialSpawnDelay >= 0)
        {
            initialSpawnDelay -= Time.deltaTime;
        }

        if (initialSpawnDelay <= 0 && var == 1)
        {
            StartCoroutine(CreateNewObject());
            StopCoroutine(CreateNewObject());
            var--;
        }

    }
    IEnumerator CreateInitialObject()
    {
        while (i < initialSpawnCount)
        {
            GetRandomPosition();
            int k;
            k = Random.Range(1, 101);
            if (k <= 80)  // cost 별로 스폰 확률 지정  1코스트 -> 80퍼
            {
                k = Random.Range(0, newTailCost1.Length);
                GameObject PoolEnemy = Instantiate(newTailCost1[k], spawnPos, transform.rotation);
            }
            else if (k > 80 && k <= 95)
            {
                k = Random.Range(0, newTailCost2.Length);
                GameObject PoolEnemy = Instantiate(newTailCost2[k], spawnPos, transform.rotation);
            }
            else if (k > 95)
            {
                k = Random.Range(0, newTailCost3.Length);
                GameObject PoolEnemy = Instantiate(newTailCost3[k], spawnPos, transform.rotation);
            }
            i++;
            yield return new WaitForSeconds(1f);
        }
        yield break;
    }
    IEnumerator CreateNewObject()
    {
        while (SpawnCount < SpawnCountMax)
        {
            GetRandomPosition();
            int k;
            k = Random.Range(1,101);
            if (k <= 80)
            {
                k = Random.Range(0, newTailCost1.Length);
                GameObject PoolEnemy = Instantiate(newTailCost1[k], spawnPos, transform.rotation);
            }
            else if (k > 80 && k <= 95)
            {
                k = Random.Range(0, newTailCost2.Length);
                GameObject PoolEnemy = Instantiate(newTailCost2[k], spawnPos, transform.rotation);
            }
            else if (k > 95)
            {
                k = Random.Range(0, newTailCost3.Length);
                GameObject PoolEnemy = Instantiate(newTailCost3[k], spawnPos, transform.rotation);
            }
            SpawnCount++;
            yield return new WaitForSeconds(spawnDelay);
        }

    }
    private Vector3 GetRandomPosition()
    {
        Vector2 basePosition = TailPosition.position;

        float posX = basePosition.x + Random.Range(-15, 15);
        float posY = basePosition.y + Random.Range(-15, 15);


        spawnPos = new Vector2(posX, posY);
        return spawnPos;
    }
}
