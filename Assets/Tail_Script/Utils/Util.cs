using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class Util
{
    // GameObject 호출을 위한
    public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
    {
        Transform transform =FindChild<Transform>(go, name, recursive);
        if(transform == null)
        {
            return null;
        }
        return transform.gameObject;
    }


    // 최상위 부모, 이름 미입력시 타입으로만 비교, 재귀호출 -> 자식의 자식도 호출할것인지, : 유니티 엔진.오브젝트만 스캔
    public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
    {
        if (go == null)
        {
            return null;
        }
        if(recursive == false)
        {
            for(int i= 0; i< go.transform.childCount; i++)
            {
                Transform transform = go.transform.GetChild(i);
                if (string.IsNullOrEmpty(name) || transform.name == name)
                {
                    T component = transform.GetComponent<T>();
                    if (component != null)
                    {
                        return component;
                    }
                }
            }
        }
        else
        {
            foreach(T component in go.GetComponentsInChildren<T>(true))  // true -> 꺼져있는 오브젝트도 스캔
            {
                if(string.IsNullOrEmpty(name) || component.name == name)
                {
                    return component;
                }
            }

        }
        return null;
    }
}
