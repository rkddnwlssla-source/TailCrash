using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    //animate the sprite color base on the gradient and time
    public class SpriteColorAnimation : MonoBehaviour
    {
        public Gradient gradient;
        public float time;
        public float delaytime;

        private SpriteRenderer sr;
        private float timer;
        private float timer2;


        private void Start()
        {
            timer = time * Random.value;
            sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if(timer2 < delaytime)
            {
                timer2 += Time.deltaTime;
            }
            else
            {
                if (sr)
                {
                    timer += Time.deltaTime;
                    if (timer > time) timer = 0.0f;

                    sr.color = gradient.Evaluate(timer / time);
                }
            }
        }
    }
}
