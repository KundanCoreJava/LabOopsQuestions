using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class SumOfFirstTenNumbers
    {
        public int Sum()
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum = sum + i;
            }
            return sum;
        }
        static void Main(string[] args)
        {
            SumOfFirstTenNumbers obj = new SumOfFirstTenNumbers();
           
            Console.WriteLine($"sum {obj.Sum()}");

            Console.ReadLine();
        }

    }
}
