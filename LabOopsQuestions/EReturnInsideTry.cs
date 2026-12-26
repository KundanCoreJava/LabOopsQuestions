using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace LabOopsQuestions
{
    internal class EReturnInsideTry
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter 1st number: ");
                int x = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Enter 2nd number: ");
                int y = int.Parse(Console.ReadLine()!);

                if(y==1)
                {
                    return;
                }

            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {

            Console.WriteLine("Finally block got executed.");
            }
        }
    }
}
