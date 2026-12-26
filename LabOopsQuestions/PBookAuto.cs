using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PBookAuto
    {
        public string Title { get; set; } = "Unknown";

        public int Pages { get; } = 100;
        static void Main(string[] args)
        {
            PBookAuto p  = new PBookAuto();
            Console.WriteLine("Title: " + p.Title);
            Console.WriteLine("Pages: " + p.Pages);
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            title = "C# Basics";
            Console.WriteLine("Title: " + title);
        }
    }
}
