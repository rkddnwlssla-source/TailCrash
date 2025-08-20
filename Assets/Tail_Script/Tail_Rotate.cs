using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_Rotate : MonoBehaviour
{

    public float rotateSpeed;


    private void Start()
    {

    }

    private void Update()
    {
        gameObject.transform.Rotate(new Vector3(0, 0, rotateSpeed * Time.deltaTime));
      
    }
}
