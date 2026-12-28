using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate string SayHello1(string name);
    internal class DelegateDemo1
    {
        public static string SayHello(string name)
        {
            return $"Hello {name}";
        }
        static void Main(string[] args)
        {
            DelegateDemo1 obj = new DelegateDemo1();
            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();
            SayHello1 sh = SayHello;
            Console.WriteLine(sh(name));
        }
    }
}
