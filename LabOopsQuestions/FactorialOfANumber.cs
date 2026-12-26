using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class FactorialOfANumber
    {
        public int Factorial(int x)
        {
            int fact = 1;
            for(int i = 1; i <= x; i++)
            {
                fact = fact * i;
            }
            return fact;
        }

        static void Main(string[] args)
        {
            FactorialOfANumber obj = new FactorialOfANumber();
            Console.WriteLine(obj.Factorial(5));
        }
    }
}
