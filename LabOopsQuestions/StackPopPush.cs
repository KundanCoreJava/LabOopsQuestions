using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace LabOopsQuestions
{
    internal class StackPopPush
    {
        static void Main(string[] args)
        {
            Stack s1 = new Stack();
            s1.Push("Monday");
            s1.Push("Tuesday");
            s1.Push("Wednesday");
            s1.Push("Thursday");
            s1.Push("Friday");
            Console.Write("stack: ");
            foreach (string s in s1)
            {
                Console.Write( " " + s);
            }
            Console.WriteLine();
            Console.Write("Popped: ");

            s1.Pop();
            foreach (string s in s1)
            {
                Console.Write(" " + s);
            }
            Console.ReadLine();
        }
    }
}
