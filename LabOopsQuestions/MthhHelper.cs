using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    static class MthhHelper
    {
        static MthhHelper()
        {
            Console.WriteLine("Static constructor of MathHelper is called.");
        }
        public static int Square(int x)
        {
            return x * x;
        }

        public static int Cube(int x)
        {
            return x * x * x;
        }
    }

    internal class Program1
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main Method is called !");
            Console.WriteLine("Square of 5 = "+ MthhHelper.Square(5));
            Console.WriteLine("Cube of 5 = " + MthhHelper.Cube(5));
        }
    }
}
