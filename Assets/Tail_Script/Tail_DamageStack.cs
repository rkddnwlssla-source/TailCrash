using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_DamageStack : MonoBehaviour
{
    [HideInInspector] public int boomStack;
    float timer;
    [HideInInspector] public bool isStack;
    private void Start()
    {
    }
    private void Update()
    {
        switch (boomStack)
        {
            case 1:
                transform.GetChild(0).gameObject.SetActive(true);
                if (timer < 0)
                {
                    transform.GetChild(0).gameObject.SetActive(false);
                    boomStack = 0;
                    timer = 3;
                }
                break;
            case 2:
                transform.GetChild(1).gameObject.SetActive(true);
                if (timer < 0)
                {
                    transform.GetChild(1).gameObject.SetActive(false);
                    boomStack = 1;
                    timer = 3;
                }
                break;
            case 3:
                transform.GetChild(2).gameObject.SetActive(true);
                if (timer < 0)
                {
                    transform.GetChild(2).gameObject.SetActive(false);
                    boomStack = 2;
                    timer = 3;
                }
                break;
            case 4:
                transform.GetChild(3).gameObject.SetActive(true);
                if (timer < 0)
                {
                    transform.GetChild(3).gameObject.SetActive(false);
                    boomStack = 3;
                    timer = 3;
                }
                break;
            case 5:
                transform.GetChild(4).gameObject.SetActive(true);
                if (timer < 0)
                {
                    transform.GetChild(4).gameObject.SetActive(false);
                    boomStack = 4;
                    timer = 3;
                }
                break;
            case 6:
                boomStack = 5;
                timer = 3;
                break;

            default:
                for (int i = 0; i < 5; i++)
                {
                    transform.GetChild(i).gameObject.SetActive(false);
                }
                break;
        }
        if(isStack == true)
        {
            isStack = false;
            timer = 3;
        }
        if (boomStack > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            timer = 3;
        }
    }
}
