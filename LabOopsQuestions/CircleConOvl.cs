using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class CircleConOvl
    {
        double Radius;
        string? color;
        public CircleConOvl()
        {
        }
        public CircleConOvl(double Radius, string? color)
        {
            this.Radius = Radius;
            this.color = color;
        }
        public CircleConOvl(double Radius)
        {
            this.Radius = Radius;
        }
        public CircleConOvl(string? color)
        {
            this.color = color;
        }
        public void Display()
        {
            Console.WriteLine($"Radius: {Radius}, Color: {color}, Area: {3.14 * Radius * Radius}");
        }

        static void Main(string[] args)
        {
            CircleConOvl obj1 = new CircleConOvl();
            CircleConOvl obj2 = new CircleConOvl(2);
            CircleConOvl obj3 = new CircleConOvl("Red");
            CircleConOvl obj4 = new CircleConOvl(2,"Red");
            obj1.Display();
            obj2.Display();
            obj3.Display();
            obj4.Display();
        }
    }
}
