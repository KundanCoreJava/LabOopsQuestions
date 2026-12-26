using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class NamesDemo
    {
        public void ShowNames(params string[] names)
        {
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }
        static void Main(string[] args)
        {
            NamesDemo obj = new NamesDemo();
            obj.ShowNames("Ravi","Sita");
            obj.ShowNames("Anil", "Kiran", "Meena", "Raju");
        }
    }
}