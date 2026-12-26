using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Resourcescs : IDisposable
    {
        private string name;

        public Resourcescs(string name)
        {
            this.name = name;
            Console.WriteLine(name + " opened");
        }

        public void Dispose()
        {
            Console.WriteLine(name + " closed");
        }
    }

    class TestResources
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter resource name: ");  
            string n = Console.ReadLine();
            Resourcescs r = new Resourcescs(n);
            Console.WriteLine("Working with " + n);
            r.Dispose();
        }
    }
}
