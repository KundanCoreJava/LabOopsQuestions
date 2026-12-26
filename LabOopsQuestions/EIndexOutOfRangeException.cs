using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace LabOopsQuestions
{
    internal class EIndexOutOfRangeException
    {
        static void Main(string[] args)
        {
            int[] marks = { 70, 80, 90 };

            //Console.WriteLine("Enter Index: ");
            //int index = int.Parse(Console.ReadLine()!);

            try
            {
                Console.WriteLine("Enter Index: ");
                int index = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Marks: " + marks[index]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Invalid index. Enter a number from 0 to 2.");
            }
        }

    }
}
