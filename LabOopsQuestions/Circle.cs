using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Circle
    {
        static double pi;
        double radius;

        static void Main(string[] args)
        {
            Circle.pi = 3.14;

            Circle c1 = new Circle();
            c1.radius = 2;
            Circle c2 = new Circle();
            c2.radius = 5;
            Circle c3= new Circle();
            c3.radius = 7;
            Console.WriteLine("Area of Circle 1: "+ (pi*c1.radius*c1.radius));
            Console.WriteLine("Area of Circle 2: " + (pi * c2.radius * c2.radius));
            Console.WriteLine("Area of Circle 3: " + (pi * c3.radius * c3.radius));


        }
    }
}
