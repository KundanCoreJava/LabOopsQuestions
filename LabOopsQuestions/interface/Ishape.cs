using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface Ishape
    {
        void CalculateArea();
    }

    class Rectangle12 : Ishape
    {
        double length;
        double breadth;
        public Rectangle12(double length, double breadth) 
        {
            this.length = length;
            this.breadth = breadth;
        }
        public void CalculateArea()
        {
            Console.WriteLine("Rectangle area: " + (length*breadth));
        }
    }

    class TestIshape
    {
        static void Main(string[] args)
        {
            Rectangle12 rec = new Rectangle12(5,4);
            rec.CalculateArea();

        }
    }
}
