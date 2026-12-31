using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class ArrayListEx2
    {
        static void Main(string[] args)
        {
            ArrayList li = new ArrayList();
            Console.WriteLine("Initial Capacity: " + li.Capacity);
            li.Add('A');
            Console.WriteLine("Capacity after adding 1st item: " + li.Capacity);
            li.Add(100);
            li.Add(34.56);
            li.Add(false);
            Console.WriteLine("Capacity after adding 4th item: " + li.Capacity);
            li.Add("Hello");
            Console.WriteLine("Capacity after adding 5th item: " + li.Capacity);

        }
    }
}
