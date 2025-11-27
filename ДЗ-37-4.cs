using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] array1 = { "1", "2", "1" };
        string[] array2 = { "3", "2" };

        List<string> result = CombineArraysWithoutDuplicates(array1, array2);

        Console.WriteLine("Результат: {" + string.Join(", ", result) + "}");
    }

    static List<string> CombineArraysWithoutDuplicates(string[] array1, string[] array2)
    {
        HashSet<string> uniqueItems = new HashSet<string>();

        AddItems(uniqueItems, array1);
        AddItems(uniqueItems, array2);

        return new List<string>(uniqueItems);
    }

    static void AddItems(HashSet<string> targetSet, string[] sourceArray)
    {
        foreach (string item in sourceArray)
        {
            targetSet.Add(item);
        }
    }
}