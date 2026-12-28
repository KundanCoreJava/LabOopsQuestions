using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate void MathDelegate1(int x, int y);
    internal class DeligateDemo2
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"The sum of {x} and {y} is: {x + y}");
        }
        public void Sub(int x, int y)
        {
            Console.WriteLine($"The sub of {x} and {y} is: {x - y}");
        }

        static void Main(string[] args)
        {
            DeligateDemo2 obj = new DeligateDemo2();
            Console.WriteLine("Enter first number:");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int num2 = int.Parse(Console.ReadLine());
            MathDelegate1 md = obj.Add;
            md += obj.Sub;
            md(num1, num2);
        }
    }
}
