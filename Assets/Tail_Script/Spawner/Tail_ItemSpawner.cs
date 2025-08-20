using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

public class Tail_ItemSpawner : MonoBehaviour
{
    GameObject Item;  // public 안쓰고 경로로 설정
    Transform ItemPosition;
    public int SpawnCountMax;   // 한스테이지에서 스폰 최대갯수 제한
    int SpawnCount;
    public float initialSpawnDelay;// 시작후 생성되는 초기 딜레이
    public float spawnDelay; // 생성후 다음 생성까지 딜레이
    public float initialSpawnCount;  //초기 바로 생성되는 꼬리갯수
    Vector2 spawnPos;
    int var;
    int i;


    private void Awake()
    {
        //Item = Tail_GameManager.ResourceManager().PrefabLoad<GameObject>($"Tail_Prefab/Enchant_Crystal");
        //Item = Tail_Manager.Resource.PrefabLoad<GameObject>($"Tail_Prefab/Enchant_Crystal");

        Item = Resources.Load<GameObject>("Tail_Prefab/Enchant_Crystal");
        ItemPosition = gameObject.transform;
        SpawnCount = 0;
        var = 1;
        i = 0;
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
            GameObject PoolEnemy = Instantiate(Item, spawnPos, transform.rotation);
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
            GameObject PoolEnemy = Instantiate(Item, spawnPos, transform.rotation);
            SpawnCount++;
            yield return new WaitForSeconds(spawnDelay);
        }

    }
    private Vector3 GetRandomPosition()
    {
        Vector2 basePosition = ItemPosition.position;

        float posX = basePosition.x + Random.Range(-15, 15);
        float posY = basePosition.y + Random.Range(-15, 15);


        spawnPos = new Vector2(posX, posY);
        return spawnPos;
    }
}
