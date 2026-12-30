using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate int SquareDelegate(int n);
    public delegate bool CheckDelegate(int n);
    internal class LambdaDelSqEVn
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            SquareDelegate square = n => n * n;
            CheckDelegate isEven = n => n % 2 == 0;


            square(number);
            isEven(number);
            Console.WriteLine($"Square of {number} is {square(number)}");
            Console.WriteLine($"{number} is ({isEven(number)}) ");

        }
    }
}
