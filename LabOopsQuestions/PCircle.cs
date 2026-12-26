using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PCircle
    {
        public double radius = 12.34;


        static void Main(string[] args)
        {
            PCircle pc = new PCircle();
            

            Console.WriteLine("Old Radius: " + pc.radius);

            pc.radius = 56.78;
            Console.WriteLine("New Radius: "+pc.radius);

        }
    }
}
