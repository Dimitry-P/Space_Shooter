using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[DisallowMultipleComponent]
public abstract class SingletonBase<T> : MonoBehaviour where T:MonoBehaviour
{
        public static T Instance {  get; private set; } 

        public void Init()
        {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this as T;
    }
}


