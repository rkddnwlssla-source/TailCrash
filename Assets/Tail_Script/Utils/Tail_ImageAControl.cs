using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tail_ImageAControl : MonoBehaviour
{
    private Transform image_pos;
    private Image image;
    public Gradient gradient;
    public float time;
    public float lowValue; //0~1 »çÀÌ A°ª
    public float highValue; // 0~1


    private float timer;
    private float colorVal;
    bool A;

    private void Start()
    {
        image_pos = gameObject.GetComponent<RectTransform>();
        //timer = time * Random.value;
        timer += Time.deltaTime;

        image = GetComponent<Image>();
    }

    private void Update()
   {       
        if (image)
        {
            if (0 < timer && timer < time && A == false)
            {
                timer += Time.deltaTime;
            }
            else if (time > timer && timer > 0 && A == true)
            {
                timer -= Time.deltaTime;
            }
            else if(time < timer)
            {
                A = true;
                timer -= Time.deltaTime;
            }
            else if (timer <= 0)
            {
                A = false;
                timer += Time.deltaTime;
            }

            colorVal = (timer / time)* (highValue-lowValue) +lowValue; 
            image.color = new Color(image.color.r, image.color.g, image.color.b, colorVal);
        }
    }
}
