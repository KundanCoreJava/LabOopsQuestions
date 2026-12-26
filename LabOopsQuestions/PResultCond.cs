using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PResultCond
    {
        int _marks;

        public int Marks 
        { 
            get { return _marks;
        }
            set 
            {
                if(value >=0 && value <=100)
                {
                    _marks = value;
                }
                else
                {
                    Console.WriteLine("Invalid marks!");
                }
            } 
        }
          static void Main(string[] args)
          {
             PResultCond pr = new PResultCond();
            pr.Marks = 85;
            Console.WriteLine("Marks: " + pr.Marks);

            pr.Marks = 150;
            Console.WriteLine("Marks: " + pr.Marks);
        }
    }
}
