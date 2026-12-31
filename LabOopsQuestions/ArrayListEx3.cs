using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class ArrayListEx3
    {
        static void Main(string[] args)
        {
            ArrayList li = new ArrayList();
            li.Add('A');
            li.Add(100);
            li.Add(false);
            li.Add(34.56);
            li.Add("Hello");

            for(int i = 0; i<li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }
            Console.WriteLine();
            li.Remove(false);
            Console.Write("After Remove: ");

            for (int i = 0; i < li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }
            Console.WriteLine();
            li.RemoveAt(0);
            Console.Write("After RemoveAt: ");

            for (int i = 0; i < li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }
            Console.WriteLine();
            li.RemoveRange(1,1);
            Console.Write("After RemoveRange: ");

            for (int i = 0; i < li.Count; i++)
            {
                Console.Write(li[i] + " ");
            }
        }
    }
}
