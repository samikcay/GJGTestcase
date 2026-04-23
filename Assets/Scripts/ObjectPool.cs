using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance;

    public Queue<GameObject> _pool = new Queue<GameObject>();
    public GameObject prefab;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void FillPool(int size)
    {
        if (_pool.Count == 0)
        {
            for (int i = 0; i < size; i++)
            {
                GameObject obj = Instantiate(prefab);
                obj.transform.SetParent(transform);
                obj.SetActive(false);
                _pool.Enqueue(obj);
            }
        }
    }

    public GameObject GetObject()
    {
        if (_pool.Count > 0)
        {
            GameObject obj = _pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
             return Instantiate(prefab);
        }
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }
}
