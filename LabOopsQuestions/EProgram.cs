using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class EProgram
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter 1st number: ");
                int x = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 2st number: ");
                int y = int.Parse(Console.ReadLine()!);
                int z = x / y;
                Console.WriteLine("The result of division is: " + z);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("End of the program");
        }
    }
}
