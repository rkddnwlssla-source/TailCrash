using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_PortalSpawner : MonoBehaviour
{
    // Color
    public List<SpriteRenderer> runes;
    private Color curColor;
    public Color targetColor;

    // Item
    public GameObject Item;  // prefab 없을시 경로로 자동 설정
    bool isSpawnOk;  // 소환 조건 만족했는지
    bool isEnemySpawned; // 적소환 되고난 다음인지
    //bool isItemspawn;  // 아이템이 스폰된 상태인지
    //public int spawnTime; // 아이템 스폰시간
    //public int initialSpawnTime; // 아이템 최초스폰시간
    Vector2 spawnPos; // 아이템 스폰 위치 조절
    bool isCoroutineRunnging;
    float breakTime; // 오류발생해서 넣은시간

    //외부참조
    Tail_ObjectManager ObjectManager;

    private void Awake()
    {
        if (Item == null)
        {
            Item = Resources.Load<GameObject>("Tail_Prefab/Portal");
        }
        isSpawnOk = false;
        isEnemySpawned = false;
        breakTime = 10;
    }
    private void Start()
    {
        ObjectManager = Tail_ObjectManager.GetInstance_ObjectManager();
        spawnPos = new Vector2(transform.position.x, transform.position.y + 2.5f);  //스포너(본체) 크기에 따라 위치 변경        
    }

    private void Update()
    {
        if(breakTime >= 0)
        {
            breakTime -= Time.deltaTime;
        }
        if(ObjectManager.AwakeEnemyCntNum>0)    // 소환 조건 설정, 몬스터 생성후, 0이하로 떨어지면 포탈소환
        {
            isEnemySpawned = true;
        }
        if (isEnemySpawned = true && ObjectManager.AwakeEnemyCntNum <= 0 && breakTime<0)   
        {
            isSpawnOk = true;
        }

        if (isSpawnOk == true)  // 소환조건 만족시
        {
            targetColor.a = 1;
            if (isCoroutineRunnging == false)
            {
                StartCoroutine(CreatePortal());
            }
            curColor = Color.Lerp(curColor, targetColor, 10 * Time.deltaTime);

            foreach (var runeColor in runes)
            {
                runeColor.color = curColor;
            }
        }
    }

    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Item_1"))
    //    {
    //        targetColor.a = 1;
    //    }
    //    else
    //    {
    //        isItemspawn = false;
    //        targetColor.a = 0;
    //        if (isCoroutineRunnging == false)
    //        {
    //            isCoroutineRunnging = true;
    //            StartCoroutine(CreateItem());
    //        }
    //    }
    //}

    //IEnumerator CreateInitialItem()
    //{
    //    yield return new WaitForSeconds(initialSpawnTime);
    //    if (isItemspawn == false)
    //    {
    //        isItemspawn = true;
    //        GameObject ItemInstantiate = Instantiate(Item, spawnPos, transform.rotation);
    //        yield break;
    //    }
    //}
    IEnumerator CreatePortal()
    {
        isCoroutineRunnging = true; // 반복실행 방지
        yield return new WaitForSeconds(1f);
        GameObject portal = Instantiate(Item, spawnPos, transform.rotation);
        yield break;
        //if (isItemspawn == false)
        //{
        //    yield return new WaitForSeconds(spawnTime);
        //    if (isItemspawn == false)
        //    {
        //        isItemspawn = true;
        //        GameObject ItemInstantiate = Instantiate(Item, spawnPos, transform.rotation);
        //        isCoroutineRunnging = false;
        //        yield break;
        //    }
        //}
    }
}
