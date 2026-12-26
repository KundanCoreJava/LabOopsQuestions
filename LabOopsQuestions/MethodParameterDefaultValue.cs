using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class MethodParameterDefaultValue
    {
        public void AddNums(int x, int y = 50, int z = 25)
        {
            int sum = x + y + z;

            Console.WriteLine("Sum of given 3 no's is: " + sum);
        }

        static void Main(string[] args)
        {
            MethodParameterDefaultValue obj = new MethodParameterDefaultValue();

            // Passing only x
            obj.AddNums(100);

            // Passing x and y
            obj.AddNums(100, 100);

            // Passing x and z using named argument
            obj.AddNums(100, z: 100);

            // Passing all three values
            obj.AddNums(100, 100, 100);
        }
    }
}
