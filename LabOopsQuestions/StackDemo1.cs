using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace LabOopsQuestions
{
    internal class StackDemo1
    {
        static void Main(string[] args)
        {
            Stack s1 = new Stack();
            s1.Push('A');
            s1.Push(100);
            s1.Push(false);
            s1.Push(34.56);
            s1.Push("Hello");

            foreach (object i in s1)
            {
                Console.WriteLine(i);
            }

            Console.ReadLine();

        }
    }
}
