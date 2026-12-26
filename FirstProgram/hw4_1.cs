using System;

namespace CSharpArraysMyList;

internal class Program
{
    private static void Main()
    {
        Random rnd = new Random();
        int[] arr = new int[10];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(1, 100);
        }

        Console.WriteLine("Initial random array:");
        PrintArray(arr);

        // 1. BubbleSort
        BubbleSort(arr);
        Console.WriteLine("After BubbleSort:");
        PrintArray(arr);

        // 2. Reverse
        Reverse(arr);
        Console.WriteLine("After Reverse:");
        PrintArray(arr);

        // 3. IndexOf
        int existing = arr[0];
        Console.WriteLine($"IndexOf({existing}): {IndexOf(arr, existing)}");
        Console.WriteLine($"IndexOf(999): {IndexOf(arr, 999)}");

        // 4. LastIndexOf
        int[] dupArr = { 1, 5, 3, 5, 7, 5, 2 };
        Console.WriteLine($"LastIndexOf(5): {LastIndexOf(dupArr, 5)}");

        // 5. Resize
        int[] numbers = { 1, 2, 3 };
        Resize(ref numbers, 5);
        Console.WriteLine("After Resize(5):");
        PrintArray(numbers);

        // 6. FindAllOddElementsInArray
        int[] odds = FindAllOddElementsInArray(arr);
        Console.WriteLine("Odd elements:");
        PrintArray(odds);

        // MyList tests
        Console.WriteLine("\n--- MyList tests ---");
        MyList<int> list = new MyList<int>(2);
        list.Add(10);
        list.Add(20);
        list.Add(30); // Capacity doubles: 2 -> 4
        list.Print();

        list.RemoveAt(1);
        list.Print();

        list.Remove(10);
        list.Print();

        Console.WriteLine($"Contains(30): {list.Contains(30)}");
        Console.WriteLine($"Contains(99): {list.Contains(99)}");
    }

    private static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + (i < arr.Length - 1 ? " " : ""));
        }
        Console.WriteLine();
    }

    private static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapped = true;
                }
            }
            if (!swapped)
                break;
        }
    }

    private static void Reverse(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;
        while (left < right)
        {
            (arr[left], arr[right]) = (arr[right], arr[left]);
            left++;
            right--;
        }
    }

    private static int IndexOf(int[] arr, int value)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == value)
                return i;
        }
        return -1;
    }

    private static int LastIndexOf(int[] arr, int value)
    {
        for (int i = arr.Length - 1; i >= 0; i--)
        {
            if (arr[i] == value)
                return i;
        }
        return -1;
    }

    private static void Resize(ref int[] arr, int newSize)
    {
        int[] newArr = new int[newSize];
        int copyCount = arr.Length < newSize ? arr.Length : newSize;
        for (int i = 0; i < copyCount; i++)
        {
            newArr[i] = arr[i];
        }
        arr = newArr;
    }

    private static int[] FindAllOddElementsInArray(int[] arr)
    {
        int oddCount = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 != 0)
                oddCount++;
        }

        int[] result = new int[oddCount];
        int idx = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 != 0)
            {
                result[idx] = arr[i];
                idx++;
            }
        }
        return result;
    }
}