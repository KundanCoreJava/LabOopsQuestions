using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class LargestDemo
    {
        public void FindLargest(params int[] arr)
        {
            int largest = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                if(arr[i] > largest)
                {
                    largest = arr[i];
                }
            }
            Console.WriteLine("Largest number is :"+largest);
        }
        static void Main(string[] args)
        {
            LargestDemo obj = new LargestDemo();
            obj.FindLargest(12,12,13);
            obj.FindLargest(12, 12, 13,40);
        }
    }
}
