using System.Drawing;

namespace LabOopsQuestions
{
    internal class RectangleArea
    {
        int length;
        int width;
        static int sides = 4;

        public static void CalculateArea()
        {
            RectangleArea obj = new RectangleArea();
            Console.WriteLine("Enter Length:");
            obj.length=int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter Width:");
            obj.width=int.Parse(Console.ReadLine()!);

            int area = obj.length * obj.width;

            Console.WriteLine("Area of Rectangle :"+area);
        }

        public void Display()
        {
            Console.WriteLine("Number of sides:" + sides);
        }

        static void Main(string[] args)
        {
            RectangleArea.CalculateArea();

            RectangleArea obj1 = new RectangleArea();
            obj1.Display();
        }

    }
}
