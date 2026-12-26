using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class ThreeMatrixAddcs
    {
        int a, b, c, d, e, f, g, h, i;

        public ThreeMatrixAddcs(int a, int b, int c, int d, int e,
                      int f, int g, int h, int i)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
        }

        public override string ToString()
        {
            return a + "  " + b + "  " + c + "\n" +
                   d + "  " + e + "  " + f + "\n" +
                   g + "  " + h + "  " + i;
        }

        public static ThreeMatrixAddcs operator +(ThreeMatrixAddcs m1, ThreeMatrixAddcs m2)
        {
            return new ThreeMatrixAddcs(
                m1.a + m2.a,
                m1.b + m2.b,
                m1.c + m2.c,
                m1.d + m2.d,
                m1.e + m2.e,
                m1.f + m2.f,
                m1.g + m2.g,
                m1.h + m2.h,
                m1.i + m2.i
            );
        }
    }
}
