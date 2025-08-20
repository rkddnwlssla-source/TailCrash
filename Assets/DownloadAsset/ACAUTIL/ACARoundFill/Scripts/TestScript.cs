using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    public ImgsFillDynamic ImgsFD;

    private void Update()
    {
        // Just Test >___<~*
        if (Input.GetKeyDown(KeyCode.Space))
            this.ImgsFD.SetValue(Random.Range(0F, 1F), false, Random.Range(1F, 2F));

        if (Input.GetKeyDown(KeyCode.LeftShift))
            this.ImgsFD.SetValue(0.2f, false, Random.Range(0.01f, 0.03f));
        if (Input.GetKeyDown(KeyCode.RightShift))
            this.ImgsFD.SetValue(0.8f, false, Random.Range(0.9f, 0.99f));
        if (Input.GetKeyDown(KeyCode.RightAlt))
            this.ImgsFD.SetValue(0.8f, false, Random.Range(0.9f, 0.99f));


    }

}
