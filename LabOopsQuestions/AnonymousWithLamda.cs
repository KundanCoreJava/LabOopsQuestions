using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class AnonymousWithLamda
    {
        static void Main(string[] args)
        {
            CalculatorDelegate cd = (a, b, c)=>
            {
                Console.WriteLine($"Product of given numbers: " + (a * b * c));
            };
            cd(10, 20, 30);
            cd(40, 50, 60);
            cd(70, 80, 90);
        }
    }
}
