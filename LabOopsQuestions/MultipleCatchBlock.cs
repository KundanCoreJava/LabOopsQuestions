using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class MultipleCatchBlock
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter 1st number: ");
                int x = int.Parse(Console.ReadLine()!);
                Console.Write("Enter 2st number: ");
                int y = int.Parse(Console.ReadLine()!);
                int z = x / y;
                Console.WriteLine("The result of division is: " + z);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Value of divisor can't be zero.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Input values must be integers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("End of the program");
        }
    }
}
