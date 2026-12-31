using System;
using System.Collections;

namespace LabOopsQuestions
{
    internal class ArrayListEx4
    {
        static void Main(string[] args)
        {
            ArrayList li = new ArrayList();

            li.Add('A');
            li.Add(100);
            li.Add(34.56);
            li.Add("Hello");

            li.Insert(2, true);

            Console.Write("Original: ");

            for (int i = 0; i < li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }

            ArrayList li2 = new ArrayList(li);

            Console.WriteLine("\n");

            Console.Write("Copy: ");

            for (int i = 0; i < li2.Count; i++)
            {
                Console.Write(li2[i] + " ");
            }

            Console.WriteLine("\n");

            Console.WriteLine("Capacity of new collection: " + li2.Capacity);

            li2.Add(false);

            Console.WriteLine("Capacity after adding new item: " + li2.Capacity);

            li2.TrimToSize();

            Console.WriteLine("Capacity after TrimToSize: " + li2.Capacity);
        }
    }
}