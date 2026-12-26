using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Class1
    {
        public void Square(ref int x)
        {
            x = x * x;
        }
        static void Main(string[] args)
        {
              Class1 obj= new Class1();
            int n = 7;
            obj.Square(ref n);
            Console.WriteLine(n);
        }
    }
}
