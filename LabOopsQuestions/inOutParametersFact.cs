using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class inOutParametersFact
    {
        public void Factorial(ref int x)
        {
            if(x == 0 || x==1)
            {
                x = 1;
            }
            else
            {
                int fact = 1;
                for (int i = 2; i <= x; i++)
                {
                    fact = fact * i;
                }
                x = fact;
            }

        }
        static void Main(string[] args)
        {

            inOutParametersFact obj = new inOutParametersFact();
             int x = 5;
            obj.Factorial(ref x);
            Console.WriteLine(x);
           
        }
    }
}
