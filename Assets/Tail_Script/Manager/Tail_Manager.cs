using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_Manager : MonoBehaviour
{
    //static Tail_Manager s_instance; // 유일한 매니저
    //static Tail_Manager Instance { get { return s_instance; } } // 유일한 매니저를 불러온다

    //Tail_InputManager _input = new Tail_InputManager();
    //Tail_ResourceManager _resource = new Tail_ResourceManager();

    //public static Tail_InputManager Input { get { return Instance._input; } }
    //public static Tail_ResourceManager Resource { get { return Instance._resource; } }

    //private void Start()
    //{
    //    Init();
    //}

    //static void Init()
    //{
    //    if (s_instance == null)
    //    {
    //        GameObject go = GameObject.Find("Manager");
    //        if (go == null)
    //        {
    //            go = new GameObject { name = "Manager" };
    //            go.AddComponent<Tail_Manager>();
    //        }
    //        s_instance = go.GetComponent<Tail_Manager>();
    //    }
    //}
}
