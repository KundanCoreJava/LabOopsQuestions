using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class TestSubtractOverloading
    {
        static void Main(string[] args)
        {
            SubtractOverlading m1 = new SubtractOverlading(20,19,18,17);
            SubtractOverlading m2 = new SubtractOverlading(15,14,13,12);
            Console.WriteLine(m1);
            Console.WriteLine(m2);
            Console.WriteLine(m1-m2);
            //m1.show();
            //m2.show();
        }
    }
}
