using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Tail_EnemySpawner : MonoBehaviour
{
    public GameObject Enemy;
    public GameObject SpawnEffect;
    public Transform EnemyPosition;
    public int SpawnCountMax;
    int SpawnCount;
    public float initialSpawnDelay;
    public float spawnDelay;
    Vector2 spawnPos;
    int var;


    private void Awake()
    {
        SpawnCount = 0;
        var = 1;
    }

    void Start()
    {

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
    IEnumerator CreateNewObject()
    {
        while (SpawnCount < SpawnCountMax)
        {
            GetRandomPosition();
            GameObject PoolEffect = Instantiate(SpawnEffect, spawnPos, transform.rotation);
            yield return new WaitForSeconds(3f);
            GameObject PoolEnemy = Instantiate(Enemy, spawnPos, transform.rotation);
            SpawnCount++;
            yield return new WaitForSeconds(spawnDelay);
        }

    }
    private Vector3 GetRandomPosition()
    {
        Vector2 basePosition = EnemyPosition.position;

        float posX = basePosition.x + Random.Range(-15,15);
        float posY = basePosition.y + Random.Range(-15,15);


        spawnPos = new Vector2(posX, posY);
        return spawnPos;
    }
}
