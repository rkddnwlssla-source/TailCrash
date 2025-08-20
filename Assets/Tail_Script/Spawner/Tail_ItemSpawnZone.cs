using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_ItemSpawnZone : MonoBehaviour
{
    // Color
    public List<SpriteRenderer> runes;
    private Color curColor;
    public Color targetColor;

    // Item
    GameObject Item;  // public 안쓰고 경로로 설정
    bool isItemspawn;  // 아이템이 스폰된 상태인지
    public int spawnTime; // 아이템 스폰시간
    public int initialSpawnTime; // 아이템 최초스폰시간
    Vector2 spawnPos; // 아이템 스폰 위치 조절
    bool isCoroutineRunnging;

    private void Awake()
    {
        Item = Resources.Load<GameObject>("Tail_Prefab/Enchant_Crystal");
    }
    private void Start()
    {
        spawnPos=new Vector2 (transform.position.x,transform.position.y+2.3f);
        StartCoroutine(CreateInitialItem());
    }

    private void Update()
    {
        curColor = Color.Lerp(curColor, targetColor, 10 * Time.deltaTime);

        foreach (var runeColor in runes)
        {
            runeColor.color = curColor;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Item_1"))
        {
            targetColor.a = 1;
        }
        else
        {
            isItemspawn = false;
            targetColor.a = 0;
            if (isCoroutineRunnging == false)
            {
                isCoroutineRunnging = true;
                StartCoroutine(CreateItem());
            }
        }
    }

    IEnumerator CreateInitialItem()
    {
        yield return new WaitForSeconds(initialSpawnTime);
        if (isItemspawn == false)
        {
            isItemspawn = true;
            GameObject ItemInstantiate = Instantiate(Item, spawnPos, transform.rotation);
            yield break;
        }
    }
    IEnumerator CreateItem()
    {
       if(isItemspawn == false)
        {
            yield return new WaitForSeconds(spawnTime);
            if (isItemspawn == false)
            {
                isItemspawn = true;
                GameObject ItemInstantiate = Instantiate(Item, spawnPos, transform.rotation);
                isCoroutineRunnging = false;
                yield break;
            }
        }
    }

}
