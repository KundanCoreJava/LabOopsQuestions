using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Person11
    {
        public Person11() {
            Console.WriteLine("Person constructor is called.");
        }
    }

    internal class Staff11 : Person11
    {
        public Staff11()
        {
            Console.WriteLine("Staff constructor is called.");
        }
    }

    internal class Teaching11 : Staff11
    {
        public Teaching11()
        {
            Console.WriteLine("Teaching constructor is called.");
        }
    }

    class Test1
    {
        static void Main(string[] args)
        {
            Teaching11 obj = new Teaching11();
        }
    }
}
