using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DeconstuctDemocs
    {
        int x, y;

        public DeconstuctDemocs(int x,int y)
        {
            this.x = x;
            this.y = y;
        }
        public void Deconstruct(out int x,out int y)
        {
            x = this.x;
            y = this.y;
        }

        static void Main(string[] args)
        {
            DeconstuctDemocs obj = new DeconstuctDemocs(10,20);
            (int x1, int y1) = obj;

            Console.WriteLine("x:" + x1);
            Console.WriteLine("y:" + y1);

            Console.WriteLine();

            var(x2,y2) = obj;

            Console.WriteLine("x:" + x2);
            Console.WriteLine("y:" + y2);

            Console.ReadLine();
        }
    }
}
