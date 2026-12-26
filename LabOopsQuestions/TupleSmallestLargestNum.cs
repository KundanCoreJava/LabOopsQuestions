
using System;

namespace LabOopsQuestions
{
    internal class TupleSmallestLargestNum
    {
        public (int, int) GetMinMax(int x, int y, int z)
        {
            int smallest, largest;

            if (x > y && x > z)
            {
                largest = x;
            }
            else if (y > x && y > z)
            {
                largest = y;
            }
            else
            {
                largest = z;
            }

            if (x < y && x < z)
            {
                smallest = x;
            }
            else if (y < x && y < z)
            {
                smallest = y;
            }
            else
            {
                smallest = z;
            }

            return (smallest, largest);
        }

        static void Main(string[] args)
        {
            TupleSmallestLargestNum obj = new TupleSmallestLargestNum();

            var result = obj.GetMinMax(45, 5, 78);

            Console.WriteLine("Smallest Number: " + result.Item1);
            Console.WriteLine("Largest Number: " + result.Item2);
        }
    }
}
