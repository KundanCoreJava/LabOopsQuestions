using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class TestMatrix
    {   
        static void Main(string[] args)
        {
            Matrix m1 = new Matrix(10, 20, 30, 40);
            Matrix m2 = new Matrix(10, 20, 30, 40);
            Matrix m3 = new Matrix(50, 60, 70, 80);
            Console.WriteLine(m1);
            Console.WriteLine(m2);
            Console.WriteLine(m1 + m2);
            Console.WriteLine(m1 - m2);
            Console.WriteLine(m1 == m2);
            Console.WriteLine(m1 == m3);
            Console.WriteLine(m1 != m2);
        }
    }
}
