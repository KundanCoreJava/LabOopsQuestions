using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class StudentCon
    {
          static StudentCon()
        {
            Console.WriteLine("Static Constructor Called !");
        }

         public StudentCon()
        {
            Console.WriteLine("Non-Static Constructor Called !");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main Method is called !");
            StudentCon obj1 = new StudentCon();
            StudentCon obj2 = new StudentCon();
        }
    }
}
