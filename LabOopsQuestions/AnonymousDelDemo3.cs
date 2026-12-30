using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate void CalculatorDelegate(int a, int b, int c);
    internal class AnonymousDelDemo3
    {
        static void Main(string[] args)
        {
            CalculatorDelegate cd = delegate (int a, int b, int c)
            {
                Console.WriteLine($"Product of given numbers: " + (a*b*c));
            };
            cd(10, 20, 30);
            cd(40, 50, 60);
            cd(70, 80, 90);
        }
    }
}
