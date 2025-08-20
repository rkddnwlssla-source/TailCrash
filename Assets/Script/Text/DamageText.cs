using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Security.Cryptography;
using Mono.Cecil;

public class DamageText : MonoBehaviour
{
    public float textSpeed;
    //public float alphaSpeed;
    public float destroyTime;
    public int damage;
    public TextMeshPro damageText;
    bool active;
    //Color alpha;

    void Start()
    {
        damageText = GetComponent<TextMeshPro>();
        damageText.text = damage.ToString();
        //alpha = damageText.color;
    }


    void Update()
    {
        if (this.isActiveAndEnabled)
        {
            if (!active)
            {
                active = true;
                Invoke("DestoryObject", destroyTime);
            }
            damageText.text = damage.ToString();
            transform.Translate(new Vector3(0, textSpeed * Time.deltaTime, 0));
            //alpha.a = Mathf.Lerp(alpha.a, 0, Time.deltaTime * alphaSpeed);
            //damageText.color = alpha;
        }
 
    }

    private void DestoryObject()
    {
        active = false;
        gameObject.SetActive(false);
    }
}
