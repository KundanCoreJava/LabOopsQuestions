using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class SwapTwoNumbers
    {
        public void SwapNum(ref int a, ref int b)
        {
            int temp;
            temp = a;
            a= b;
            b= temp;
        }
        static void Main(string[] args)
        {
            SwapTwoNumbers obj = new SwapTwoNumbers();
            int a = 10;
            int b = 20;
            Console.WriteLine($"Before Swapping a = {a},b = {b}");
            obj.SwapNum(ref a,ref b);
            Console.WriteLine($"After Swapping a = {a},b = {b}");

        }
    }
}
