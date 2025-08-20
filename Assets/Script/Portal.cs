using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [HideInInspector] public Tail_GameManager gameManager;
    //public GameManger gameManager;
    public ParticleSystem Particle;
    public Vector2 movePos_PositionAdd;
    bool isMove;
    CapsuleCollider2D capsuleCollider2D;
    CircleCollider2D circleCollider;
    bool insidePortalRange = false; // 포탈 주변 넓은 범위안에 플레이어 위치시
    Color noActiveColor;
    Color ActiveColor;



    //외부참조
    Tail_ObjectManager ObjectManager;
    private void Start()
    { 
        ObjectManager = Tail_ObjectManager.GetInstance_ObjectManager();
        //circleCollider = GetComponent<CircleCollider2D>();
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        gameManager = Tail_GameManager.GetInstance_GameManager();
        noActiveColor = new Color(0,0,0,0);
        ActiveColor = Color.white;
    }

    private void Update()
    {
        if(ObjectManager.AwakeEnemyCntNum>0)    // 소환 조건 설정, 몬스터 생성후, 0이하로 떨어지면 포탈소환
        {
            this.gameObject.GetComponent<SpriteRenderer>().color = noActiveColor;
            capsuleCollider2D.enabled = false;
        }
        else 
        {
            this.gameObject.GetComponent<SpriteRenderer>().color = ActiveColor;
            capsuleCollider2D.enabled = true;

        }

        //if (!insidePortalRange)
        //{
        //    if (this.gameObject.transform.lossyScale.x > minimumSizeVec.x)
        //    {
        //        StartCoroutine(PortalDeactive());
        //        StopCoroutine(PortalDeactive());
        //    }
        //}
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        //if (collision.gameObject.CompareTag("Player"))
        //{
        //    if (!insidePortalRange)
        //    {
        //        insidePortalRange = true;
        //        StartCoroutine(PortalActive());
        //        StopCoroutine(PortalActive());
        //    }
        //}
    }

    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        insidePortalRange = false;
    //    }
    //}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!nowCoroutine)
            {
                nowCoroutine = true;
                StartCoroutine(PlayerMove(collision));
            }
        }
    }
    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        if (!insidePortalRange)
    //        {
    //            insidePortalRange = true;
    //            StartCoroutine(PortalActive());
    //            StopCoroutine(PortalActive());
    //        }
    //    }
    //}
    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        insidePortalRange = false;
    //    }
    //}



    // public void PortalMoveButton()
    // {
    //     GameManger.StageIndex = 1;
    //     gameManager.PortalMessagePanel.SetActive(false);
    //     gameManager.SceneSave();
    //     SceneManager.LoadScene(GameManger.StageIndex);
    // }
    //public void PortalCancelButton()
    // {
    //     gameManager.PortalMessagePanel.SetActive(false);
    //     gameManager.scanObject.SetActive(true);
    // }
    bool nowCoroutine;
    IEnumerator PlayerMove(Collider2D collision)
    {
        collision.GetComponent<Rigidbody2D>().drag = 500;
        isMove = true;
        int count = 0;
        if (collision.GetComponent<Tail_Player>().CurrentRound == 1)
        {
            collision.GetComponent<Tail_Player>().CurrentRound = 2;
        }
        if (collision.GetComponent<Tail_Player>().CurrentRound == 2)
        {
            collision.GetComponent<Tail_Player>().CurrentRound = 3;
        }
        for (int i = 0; i < 20; i++)
        {
            this.gameObject.transform.localScale = new Vector3(this.gameObject.transform.localScale.x + localScaleVal * i, this.gameObject.transform.localScale.y + localScaleVal * i, 1);
            count++;
            yield return new WaitForSeconds(0.01f);
        }
            yield return new WaitForSeconds(0.8f);
        collision.transform.position = new Vector2( collision.transform.position.x + movePos_PositionAdd.x, collision.transform.position.y + movePos_PositionAdd.y);
        for (int i = 0; i < 50; i++)
        {
            if (collision.GetComponent<Tail_Player>().tail[i] != null)
            {
                collision.GetComponent<Tail_Player>().tail[i].transform.position = new Vector2(collision.GetComponent<Tail_Player>().tail[i].transform.position.x + movePos_PositionAdd.x, collision.GetComponent<Tail_Player>().tail[i].transform.position.y + movePos_PositionAdd.y);
            }
        }

        collision.GetComponent<Rigidbody2D>().drag = 0;
        this.gameObject.transform.localScale = new Vector3(this.gameObject.transform.localScale.x - localScaleVal * count, this.gameObject.transform.localScale.y - localScaleVal * count, 1);

        if (collision.GetComponent<Tail_Player>().CurrentRound == 3)
        {
            gameManager.isBossSpawnOk = true;
        }
        nowCoroutine = false;
        yield break;

    }
    float localScaleVal = 0.01f;    // 틱당 scale 배율
    Vector3 minimumSizeVec = new Vector3(1, 1, 1);
    Vector3 maxSizeVec = new Vector3(3, 3, 1);


    // 포탑 크기 조절인데 사용안함
    IEnumerator PortalActive()
    {
        if (this.gameObject.transform.lossyScale.x < maxSizeVec.x)
        {
            for (int i = 0; i < 100; i++)
            {
                this.gameObject.transform.localScale = new Vector3( this.gameObject.transform.localScale.x + localScaleVal * i, this.gameObject.transform.localScale.y + localScaleVal * i, 1);
            }
        }
        yield break;
    }
    IEnumerator PortalDeactive()
    {
        if (this.gameObject.transform.lossyScale.x > minimumSizeVec.x)
        {
            for (int i = 0; i < 100; i++)
            {
                this.gameObject.transform.localScale = new Vector3(this.gameObject.transform.localScale.x - localScaleVal * i, this.gameObject.transform.localScale.y - localScaleVal * i, 1);
            }
        }
        yield break;
    }
}
