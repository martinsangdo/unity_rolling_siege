using UnityEngine;

// Prefab roots must be inactive. The fixed array also owns the live objects.
public sealed class SimpleObjectPool<T> where T : Component
{
    readonly T[] items;
    public SimpleObjectPool(T prefab, int capacity, Transform parent)
    {
        items = new T[capacity];
        for (int i = 0; i < capacity; i++)
            items[i] = Object.Instantiate(prefab, parent);
    }

    public T Free()
    {
        foreach (var item in items)
            if (!item.gameObject.activeSelf) return item;
        return null;
    }

    public bool Busy => FreeCount() != items.Length;
    int FreeCount()
    {
        int n = 0;
        foreach (var item in items)
            if (!item.gameObject.activeSelf) n++;
        return n;
    }
}
