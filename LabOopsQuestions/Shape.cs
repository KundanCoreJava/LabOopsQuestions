
using System;

namespace LabOopsQuestions
{
    internal abstract class Shape
    {
        public abstract void CalculateArea();
    }

    class Circle1 : Shape
    {
        double radius;

        public Circle1(double radius)
        {
            this.radius = radius;
        }

        public override void CalculateArea()
        {
            Console.WriteLine("Area of Circle: " + (3.14 * radius * radius));
        }
    }

    class Rectangle : Shape
    {
        double length;
        double breadth;

        public Rectangle(double length, double breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }

        public override void CalculateArea()
        {
            Console.WriteLine("Area of Rectangle: " + (length * breadth));
        }
    }

    class TestShape
    {
        static void Main(string[] args)
        {
            Console.Write("Enter shape (Circle/Rectangle): ");
            string shape = Console.ReadLine()!;

            if (shape.ToLower() == "circle")
            {
                Console.Write("Enter radius: ");
                double radius = double.Parse(Console.ReadLine()!);

                Shape s = new Circle1(radius);
                s.CalculateArea();
            }
            else if (shape.ToLower() == "rectangle")
            {
                Console.Write("Enter length: ");
                double length = double.Parse(Console.ReadLine()!);

                Console.Write("Enter breadth: ");
                double breadth = double.Parse(Console.ReadLine()!);

                Shape s = new Rectangle(length, breadth);
                s.CalculateArea();
            }
            else
            {
                Console.WriteLine("Invalid Shape");
            }
        }
    }
}
