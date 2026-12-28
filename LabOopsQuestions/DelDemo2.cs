using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DelDemo2
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"The sum of {x} and {y} is: {x + y}");
        }

        public void Sub(int x, int y)
        {
            Console.WriteLine($"The sub of {x} and {y} is: {x - y}");
        }

        public void Mul(int x, int y)
        {
            Console.WriteLine($"The mul of {x} and {y} is: {x * y}");
        }

        public void Div(int x, int y)
        {
            Console.WriteLine($"The div of {x} and {y} is: {x / y}");
        }

        public void Mod(int x, int y)
        {
            Console.WriteLine($"The mod of {x} and {y} is: {x % y}");
        }
        static void Main(string[] args)
        {
            DelDemo2 obj = new DelDemo2();

            MathDelegate md = obj.Add;  //Binding 1st method with delegate
            md += obj.Sub;               //Binding 2nd method with delegate
            md += obj.Mul;               //Binding 3rd method with delegate
            md += obj.Div;               //Binding 4th method with delegate
            md += obj.Mod;               //Binding 5th method with delegate

            md(100, 25);
            Console.WriteLine();
            md(760,20);
            Console.WriteLine();

            md -= obj.Mul;               //Unbinding 4th method from delegate
            md(930, 15);
        }
    }
}
