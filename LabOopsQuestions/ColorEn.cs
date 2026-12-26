using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class ColorEn
    {
        static void Main(string[] args)
        {
           Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Hello C#");
            Console.ResetColor();
            Console.WriteLine("Hello C#");

            Console.ReadLine();
        }
    }
}
