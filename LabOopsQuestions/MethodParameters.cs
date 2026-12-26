using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class MethodParameters
    {
        public void AddPrams( params double[] args)
        {
            double sum = 0;
            foreach(double d in args)
            {
                sum += d;
            }
            Console.WriteLine($"Sum of {args.Length} no's in the array is:{sum}");
        }
        static void Main(string[] args)
        {
            MethodParameters obj = new MethodParameters();
            obj.AddPrams(100);
            obj.AddPrams(100,200,300);
            obj.AddPrams(10.50,36.55,45.36,98.46);
        }
    }
}
