using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class LargestOfTwoNumbers
    {
        public int Largest(int a, int b)
        {
            if(a>b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }
        static void Main(string[] args)
        {
            LargestOfTwoNumbers obj = new LargestOfTwoNumbers();
             int result =obj.Largest(45, 85);
            Console.WriteLine("Largest = "+result);
            Console.ReadLine();
        }
    }
}
