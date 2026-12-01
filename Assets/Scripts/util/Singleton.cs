using System;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Component
{
    private static T _instance;
    
    [Obsolete("This is Obsolate Class")]
    public static T instance
    {
        get
        {
            if(_instance == null)
            {
                var objs = FindObjectsOfType<T>();
                if(objs.Length > 0)
                {
                    _instance = objs[0];
                }
                else if(objs.Length > 1)
                {
                    Debug.LogError($"There are {typeof(T).Name} more than one in scene");
                }
                if(_instance == null)
                {
                    GameObject gob = new GameObject();
                    gob.hideFlags = HideFlags.HideAndDontSave;
                    _instance = gob.AddComponent<T>();
                }
            }
            return _instance;
        }
    }
}

public class SingletonPersistent<T> : MonoBehaviour where T : Component
{
    public static T instance {get; private set;}
    protected virtual void Awake()
    {
        if(instance == null)
        {
            instance = this as T;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
