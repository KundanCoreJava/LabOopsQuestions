using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace LabOopsQuestions
{
    internal class ArrayListEx1
    {
        static void Main(string[] args)
        {
            ArrayList li = new ArrayList();
            li.Add('A');
            li.Add(100);
            li.Add(false);
            li.Add(34.56);
            li.Add("Hello");
            Console.WriteLine("No.of items: " + li.Count);
            foreach (object i in li)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            for(int i = 0; i < li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }

            Console.ReadLine();

        }
    }
}
