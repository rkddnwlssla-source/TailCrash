using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomText : MonoBehaviour
{
    public float timer;
    float timerVal;
    Text text;
   
    // Start is called before the first frame update
    void Start()
    {
        text = this.gameObject.GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        timerVal += Time.deltaTime;
        if(timerVal > timer)
        {
            timerVal = 0;
            this.text.color = new Color(Random.value, Random.value, Random.value);
        }
    }
}
