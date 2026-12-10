using System.Collections.Generic;
using UnityEngine;

public class ComponentPool<T>
    where T : PooledObjectTemplate
{
    private T prefab;

    private Transform parent;

    private Queue<T> availableObjects =
        new Queue<T>();

    public ComponentPool(
        T prefab,
        int initialSize,
        Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            T item = CreateObject();
            availableObjects.Enqueue(item);
        }
    }

    private T CreateObject()
    {
        T item = Object.Instantiate(prefab, parent);

        item.gameObject.SetActive(false);

        return item;
    }

    public T Get()
    {
        T item;

        if (availableObjects.Count > 0)
        {
            item = availableObjects.Dequeue();
        }
        else
        {
            item = CreateObject();
        }

        return item;
    }

    public void Release(T item)
    {
        item.DeactivateObject();
        availableObjects.Enqueue(item);
    }
}