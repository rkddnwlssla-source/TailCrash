using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tail_ImageRotate : MonoBehaviour
{

    private Transform image_pos;
    private Image image;
    public Gradient gradient;
    public float time;
    public float rotateSpeed;

    private float timer;

    private void Start()
    {
        image_pos = gameObject.GetComponent<RectTransform>();
        timer = time * Random.value;
        image = GetComponent<Image>();
    }

    private void Update()
    {
        image_pos.Rotate(new Vector3(0, 0, rotateSpeed * Time.deltaTime));
        if (image)
        {
            timer += Time.deltaTime;
            if (timer > time) timer = 0.0f;

            image.color = gradient.Evaluate(timer / time);
        }
    }
}
