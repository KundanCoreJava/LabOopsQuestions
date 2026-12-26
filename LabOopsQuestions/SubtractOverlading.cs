using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class SubtractOverlading
    {
        int a, b, c, d;

        public SubtractOverlading(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        //public void show()
        //{
        //    Console.WriteLine($"{a} {b}  \n{c} {d}");
        //}

        public override string ToString()
        {
            return a + "  " + b + "\n" + c + "  " + d + "\n";
        }

        public static SubtractOverlading operator -(SubtractOverlading m1, SubtractOverlading m2)
        {
            SubtractOverlading m = new SubtractOverlading(m1.a - m2.a, m1.b - m2.b, m1.c - m2.c, m1.d - m2.d);
            return m;
        }
    }
}
