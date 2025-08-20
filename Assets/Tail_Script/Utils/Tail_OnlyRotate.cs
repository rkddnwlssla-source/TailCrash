using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tail_OnlyRotate : MonoBehaviour
{
    private Transform image_pos;
    private Image image;

    public float rotateSpeed;

    private float timer;

    private void Start()
    {
        image_pos = gameObject.GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    private void Update()
    {
        image_pos.Rotate(new Vector3(0, 0, rotateSpeed * Time.deltaTime));

    }
}
