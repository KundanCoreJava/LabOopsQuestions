using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class TestThreeMatrix
    {
        static void Main(string[] args)
        {
            ThreeMatrixAddcs m1 = new ThreeMatrixAddcs(1, 2, 3, 4, 5, 6, 7, 8, 9);

            ThreeMatrixAddcs m2 = new ThreeMatrixAddcs(10, 20, 30, 40, 50, 60, 70, 80, 90);

            ThreeMatrixAddcs m3 = new ThreeMatrixAddcs(1, 1, 1, 1, 1, 1, 1, 1, 1);

            Console.WriteLine("Matrix 1:");
            Console.WriteLine(m1);

            Console.WriteLine("Matrix 2:");
            Console.WriteLine(m2);

            Console.WriteLine("Matrix 3:");
            Console.WriteLine(m3);

            ThreeMatrixAddcs result = m1 + m2 + m3;

            Console.WriteLine("Addition of Three Matrices:");
            Console.WriteLine(result);
        }
    }
}
