using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_ResourceManager
{
    public T PrefabLoad<T>(string path) where T : Object
    {
        return Resources.Load<T>(path);
    }

    public GameObject Instantiate(string path, Transform parent = null)
    {
        GameObject tail_Prefab = PrefabLoad<GameObject>($"Tail_Prefab/{path}");
        if(tail_Prefab = null)
        {
            Debug.Log($"Tail_Prefab 위치에서 로드 실패 : {path}");
            return null;
        }
        return Object.Instantiate(tail_Prefab, parent);
    }

  

    public void Destroy(GameObject go)
    {
        if(go = null)
        {
            return;
        }
        Object.Destroy(go);
    }

}
