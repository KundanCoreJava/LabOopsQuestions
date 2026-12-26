
using System.Threading.Channels;

namespace LabOopsQuestions.@interface
{
    internal abstract class AbsShape
    {
        public abstract double CalculateArea();
    }

    class Rectangle1 : AbsShape
    {
        double length;
        double breadth;

        public Rectangle1(double length , double breadth)

        {
            this.length = length;
            this.breadth = breadth;
        }

        public override double CalculateArea()
        {
            return length * breadth;
        }
    }

    class Circle12 : AbsShape
    {
        double radius;
        public Circle12(double radius)
        {
            this.radius = radius;
        }

        public override double CalculateArea()
        {
            return 3.14 * radius * radius;
        }
    }

    class TestAbsShape
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter length and width of rectangle:");
            double length = int.Parse(Console.ReadLine()!);
            double breadth = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter radius of circle:");
            double radius = int.Parse(Console.ReadLine()!);

            Rectangle1 rec = new Rectangle1 (5,4);
            Console.WriteLine("Area of Rectangle = " + rec.CalculateArea());
            Circle12 cir = new Circle12 (7);
            Console.WriteLine("Area of Circle = " + cir.CalculateArea());

        }
    }
}
