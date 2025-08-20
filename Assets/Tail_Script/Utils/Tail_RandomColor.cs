using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_RandomColor : MonoBehaviour
{
    SpriteRenderer sprite;
    float x, y, z;
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        StartCoroutine(TurnColor());
    }

    IEnumerator TurnColor()
    {
        x = Random.Range(10, 101);
        y = Random.Range(10, 101);
        z = Random.Range(10, 101);
        sprite.color = new Color(0.01f*x, 0.01f*y, 0.01f*z, 1);
        yield return new WaitForSeconds(0.05f);
    }
}
