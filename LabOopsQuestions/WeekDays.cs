using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class WeekDays
    {
        string[] _days = { "Monday", "Tuesday", "Wednesday", "Thrusday", "Friday", "Saturday", "Sunday" };
        public string this[int index]
        {
            get {  return _days[index]; }
        }

        static void Main(string[] args)
        {
            WeekDays w = new WeekDays();
            Console.Write("Enter day number(0-6): ");
            int n = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Day: " + w[n]);
        }
    } 
}
