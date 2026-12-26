using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PStudentsRW
    {
        string _name = "John";

        public string name
        {
            get { return _name; }
            set { _name = value;}
        }
        static void Main(string[] args)
        {
            PStudentsRW ps = new PStudentsRW();
            Console.WriteLine("Name before: " + ps.name);
            Console.WriteLine("Enter new name: ");
            string name = Console.ReadLine();
            ps.name = "Asha";
            Console.WriteLine("Name after:" + name);
        }    
    }
}
