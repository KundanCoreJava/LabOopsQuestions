using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate string WishDelegate1(string user);
    internal class AnonymousDelDemo2cs
    {
        static void Main(string[] args)
        {
            WishDelegate1 wd = delegate(string name)
            {
                return "hello " + name + " Welcome To The Application. ";
            };

            Console.WriteLine("Enter Your name: ");
            string name = Console.ReadLine()!;
            Console.WriteLine(wd(name));
          
        }
    }
}
