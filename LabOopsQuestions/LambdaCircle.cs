using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class LambdaCircle
    {
        double _radius;
        const double PI = 3.14;
        public LambdaCircle(double radius)
        {
            _radius = radius;
        }

        public double PiValue => PI;
        public double GetArea()
        {
            return 3.14 * _radius * _radius;
        }
        public double GetPerimeter()
        {
            return 2 * 3.14 * _radius;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter radius:");
            double radius = double.Parse(Console.ReadLine()!);
            LambdaCircle obj = new LambdaCircle(radius);
            Console.WriteLine("Pi: " + PI);
            Console.WriteLine("Area: " + obj.GetArea());
            Console.WriteLine("Perimeter: " + obj.GetPerimeter());
        }
    }
}