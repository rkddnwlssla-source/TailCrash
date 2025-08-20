using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_SpawnEffect : MonoBehaviour
{
    public float destroyTime;
    float currentTime;
    void Start()
    {
        currentTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime > destroyTime)
        {
            currentTime = 0;
            gameObject.SetActive(false);
        }
    }
    public void OnDestroy()
    {
        gameObject.SetActive(false);
    }
}
