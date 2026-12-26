using System;

namespace CSharpArraysMyList;

public class MyList<T>
{
    private T[] _items;
    private int _count;

    public int Count => _count;
    public int Capacity => _items.Length;

    public MyList(int initialCapacity = 4)
    {
        _items = new T[initialCapacity < 1 ? 1 : initialCapacity];
        _count = 0;
    }

    public void Add(T item)
    {
        if (_count == _items.Length)
        {
            int newCapacity = _items.Length * 2;
            T[] newArray = new T[newCapacity];

            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[i];
            }

            _items = newArray;
        }

        _items[_count] = item;
        _count++;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _count)
            throw new IndexOutOfRangeException("Index is out of range.");

        for (int i = index; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _count--;
        _items[_count] = default!;
    }

    public bool Remove(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (Equals(_items[i], item))
            {
                RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public bool Contains(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (Equals(_items[i], item))
                return true;
        }
        return false;
    }

    public void Print()
    {
        Console.Write($"[Count={Count}, Capacity={Capacity}] ");
        for (int i = 0; i < _count; i++)
        {
            Console.Write(_items[i] + (i < _count - 1 ? " " : ""));
        }
        Console.WriteLine();
    }
}