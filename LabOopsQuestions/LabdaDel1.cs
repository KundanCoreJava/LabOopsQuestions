using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class LabdaDel1
    {
        static void Main(string[] args)
        {
            WishDelegate1 wd = name=>
            {
                return "hello " + name + " Welcome To The Application. ";
            };
            Console.WriteLine(wd("Raju"));
            Console.WriteLine(wd("Pooja"));

            WishDelegate1 wd1 = name =>
            {
                return name;
            };
            Console.WriteLine(wd1("Raju"));
            
        }
    }
}
