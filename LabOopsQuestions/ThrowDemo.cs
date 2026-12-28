using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public class DivideByOddNoException : ApplicationException
    {
        public override string Message
        {
            get
            {
                return "Attempted to divide by odd number.";
            }
        }
    }

    internal class ThrowDemo
    {
        static void Main()
        {
            Console.Write("Enter 1st number: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Enter 2nd number: ");
            int y = int.Parse(Console.ReadLine());
            if (y % 2 > 0)
            {
                throw new ApplicationException();   //Either use default or parameterized constructor
                                                    //throw new ApplicationException("Divisor can't be an odd number."); 
                                                    //throw new DivideByOddNoException();     
            }
            int z = x / y;
            Console.WriteLine("The result of division is: " + z);
            Console.WriteLine("End of the Program.");
        }
    }
}
