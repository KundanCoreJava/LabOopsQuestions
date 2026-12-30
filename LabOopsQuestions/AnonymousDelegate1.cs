using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    //public delegate void MathDelegate(int x, int y);
    internal class AnonymousDelegate1
    {
        static void Main(string[] args)
        {
            MathDelegate md = delegate(int x, int y)
            {
                Console.WriteLine("Sum: " + (x + y));
                Console.WriteLine("Sub: " + (x - y));
            };
            md(10, 20);
            md(30,40);
        }
    }
}
