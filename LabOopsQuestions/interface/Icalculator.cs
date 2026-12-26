using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace LabOopsQuestions.@interface
{
    internal interface Icalculator
    {
        void Add();
        void Subtract();
    }

    class BasicCalculator : Icalculator
    {
        int a,b;

        public BasicCalculator(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        public void Add()
        {
            Console.WriteLine("Sum: " + (a+b));
        }

        public void Subtract()
        {
            Console.WriteLine("Difference" + (a - b));
        }
    }

    class TestIcalculator 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number");
            int a = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter second number");
            int b = int.Parse(Console.ReadLine()!); 
            BasicCalculator obj = new BasicCalculator(a,b);
            obj.Add();
            obj.Subtract();
        }  
    }

}
