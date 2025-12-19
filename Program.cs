using System;
using System.Collections;
using System.Collections.Generic;

public class MyLinkedList<T> : IEnumerable<T>
{
    private class Node
    {
        public T Data { get; set; }
        public Node Next { get; set; }
        public Node Prev { get; set; }
        public Node(T data)
        {
            Data = data;
            Next = null;
            Prev = null;
        }
    }

    private Node first;
    private Node last;
    private int size;
    public MyLinkedList()
    {
        first = null;last = null;size = 0;
    }
    public MyLinkedList(T[] array)
    {
        first = null;
        last = null;
        size = 0;
        if (array != null)
        {
            foreach (T item in array)
            {
                Add(item);
            }
        }
    }
    public void Add(T e)
    {
        AddLast(e);
    }
    public void AddAll(T[] array)
    {
        if (array == null) return;
        foreach (T item in array)
        {
            Add(item);
        }
    }
    public void Clear()
    {
        first = null;last = null;size = 0;
    }
    public bool Contains(object o)
    {
        if (o is T item)
        {
            Node cur = first;
            while (cur != null)
            {
                if (Equals(cur.Data, item))
                    return true;
                cur = cur.Next;
            }
        }
        return false;
    }
    public bool ContainsAll(T[] array)
    {
        if (array == null) return true;

        foreach (T item in array)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }
    public bool IsEmpty()
    {
        return size == 0;
    }
    public bool Remove(object o)
    {
        if (o is T item)
        {
            return RemoveFirstOccurrence(item);
        }
        return false;
    }
    public void RemoveAll(T[] array)
    {
        if (array == null) return;

        foreach (T item in array)
        {
            while (Contains(item))
            {
                Remove(item);
            }
        }
    }
    public void RetainAll(T[] array)
    {
        if (array == null)
        {
            Clear();
            return;
        }

        List<T> remove = new List<T>();
        Node cur = first;
        while (cur != null)
        {
            bool found = false;
            foreach (T item in array)
            {
                if (Equals(cur.Data, item))
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                remove.Add(cur.Data);
            }
            cur = cur.Next;
        }
        foreach (T item in remove)
        {
            Remove(item);
        }
    }
    public int Size()
    {
        return size;
    }
    public T[] ToArray()
    {
        T[] array = new T[size];
        Node cur = first;
        int index = 0;
        while (cur != null)
        {
            array[index++] = cur.Data;
            cur = cur.Next;
        }
        return array;
    }
    public T[] ToArray(T[] array)
    {
        if (array == null) return ToArray();
        if (array.Length < size) array = new T[size];
        Node cur = first;
        int index = 0;
        while (cur != null)
        {
            array[index++] = cur.Data;
            cur = cur.Next;
        }
        if (array.Length > size)
            array[size] = default(T);
        return array;
    }
    public void Add(int index, T e)
    {
        if (index < 0 || index > size) throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 0) AddFirst(e);
        else if (index == size) AddLast(e);
        else
        {
            Node newNode = new Node(e);
            Node cur = GetNodeAt(index);
            newNode.Prev = cur.Prev;
            newNode.Next = cur;
            cur.Prev.Next = newNode;
            cur.Prev = newNode;
            size++;
        }
    }
    public void AddAll(int index, T[] array)
    {
        if (index < 0 || index > size) throw new ArgumentOutOfRangeException(nameof(index));
        if (array == null) return;
        for (int i = 0; i < array.Length; i++)
        {
            Add(index + i, array[i]);
        }
    }
    public T Get(int index)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException(nameof(index));

        return GetNodeAt(index).Data;
    }
    public int IndexOf(object o)
    {
        if (o is T item)
        {
            Node cur = first;
            int i = 0;
            while (cur != null)
            {
                if (Equals(cur.Data, item))
                    return i;
                cur = cur.Next;
                i++;
            }
        }
        return -1;
    }
    public int LastIndexOf(object o)
    {
        if (o is T item)
        {
            Node cur = last;
            int i = size - 1;
            while (cur != null)
            {
                if (Equals(cur.Data, item))
                    return i;
                cur = cur.Prev;
                i--;
            }
        }
        return -1;
    }
    public T Remove(int index)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException(nameof(index));
        Node remove = GetNodeAt(index);
        T data = remove.Data;
        if (remove.Prev != null) remove.Prev.Next = remove.Next;
        else first = remove.Next;
        if (remove.Next != null) remove.Next.Prev = remove.Prev;
        else last = remove.Prev;
        size--;
        return data;
    }
    public T Set(int index, T e)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException(nameof(index));
        Node node = GetNodeAt(index);
        T oldData = node.Data;
        node.Data = e;
        return oldData;
    }
    public MyLinkedList<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || toIndex > size || fromIndex > toIndex) throw new ArgumentOutOfRangeException();

        MyLinkedList<T> subList = new MyLinkedList<T>();
        Node cur = GetNodeAt(fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subList.Add(cur.Data);
            cur = cur.Next;
        }

        return subList;
    }
    public T Element()
    {
        return GetFirst();
    }
    public bool Offer(T obj)
    {
        try
        {
            AddLast(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }
    public T Peek()
    {
        return PeekFirst();
    }
    public T Poll()
    {
        return PollFirst();
    }
    public void AddFirst(T obj)
    {
        Node newNode = new Node(obj);
        if (IsEmpty())
        {
            first = last = newNode;
        }
        else
        {
            newNode.Next = first;
            first.Prev = newNode;
            first = newNode;
        }
        size++;
    }

    public void AddLast(T obj)
    {
        Node newNode = new Node(obj);
        if (IsEmpty())
        {
            first = last = newNode;
        }
        else
        {
            newNode.Prev = last;
            last.Next = newNode;
            last = newNode;
        }

        size++;
    }
    public T GetFirst()
    {
        if (IsEmpty()) throw new InvalidOperationException("Список пуст");
        return first.Data;
    }

    public T GetLast()
    {
        if (IsEmpty()) throw new InvalidOperationException("Список пуст");
        return last.Data;
    }

    public bool OfferFirst(T obj)
    {
        try
        {
            AddFirst(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }
    public bool OfferLast(T obj)
    {
        try
        {
            AddLast(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }
    public T Pop()
    {
        return RemoveFirst();
    }

    public void Push(T obj)
    {
        AddFirst(obj);
    }
    public T PeekFirst()
    {
        if (IsEmpty())
            return default(T);

        return first.Data;
    }
    public T PeekLast()
    {
        if (IsEmpty())
            return default(T);

        return last.Data;
    }
    public T PollFirst()
    {
        if (IsEmpty())
            return default(T);

        return RemoveFirst();
    }
    public T PollLast()
    {
        if (IsEmpty())
            return default(T);

        return RemoveLast();
    }
    public T RemoveLast()
    {
        if (IsEmpty()) throw new InvalidOperationException("Список пуст");
        T data = last.Data;
        if (size == 1)
        {
            Clear();
        }
        else
        {
            last = last.Prev;
            last.Next = null;
            size--;
        }
        return data;
    }
    public T RemoveFirst()
    {
        if (IsEmpty()) throw new InvalidOperationException("Список пуст");
        T data = first.Data;
        if (size == 1)
        {
            Clear();
        }
        else
        {
            first = first.Next;
            first.Prev = null;
            size--;
        }
        return data;
    }
    public bool RemoveLastOccurrence(T obj)
    {
        Node cur = last;
        while (cur != null)
        {
            if (Equals(cur.Data, obj))
            {
                if (cur.Prev != null)
                    cur.Prev.Next = cur.Next;
                else
                    first = cur.Next;

                if (cur.Next != null)
                    cur.Next.Prev = cur.Prev;
                else
                    last = cur.Prev;
                size--;
                return true;
            }
            cur = cur.Prev;
        }
        return false;
    }
    public bool RemoveFirstOccurrence(T obj)
    {
        Node cur = first;
        while (cur != null)
        {
            if (Equals(cur.Data, obj))
            {
                if (cur.Prev != null)
                    cur.Prev.Next = cur.Next;
                else
                    first = cur.Next;

                if (cur.Next != null)
                    cur.Next.Prev = cur.Prev;
                else
                    last = cur.Prev;

                size--;
                return true;
            }
            cur = cur.Next;
        }
        return false;
    }
    private Node GetNodeAt(int index)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException(nameof(index));
        Node cur;
        if (index < size / 2)
        {
            cur = first;
            for (int i = 0; i < index; i++)
            {
                cur = cur.Next;
            }
        }
        else
        {
            cur = last;
            for (int i = size - 1; i > index; i--)
            {
                cur = cur.Prev;
            }
        }
        return cur;
    }
    public IEnumerator<T> GetEnumerator()
    {
        Node cur = first;
        while (cur != null)
        {
            yield return cur.Data;
            cur = cur.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
class Program
{
    static void Main()
    {
        MyLinkedList<int> list = new MyLinkedList<int>();
        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.AddFirst(123);
        list.AddLast(4);
        Console.WriteLine("Список:");
        foreach (int item in list)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        Console.WriteLine("Первый элемент: " + list.GetFirst());
        Console.WriteLine("Последний элемент: " + list.GetLast());
        list.RemoveFirst();
        list.RemoveLast();

        Console.WriteLine("После удаления первого и последнего:");
        foreach (int item in list)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
        int[] array = list.ToArray();
        Console.WriteLine("Массив:");
        foreach (int item in array)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}