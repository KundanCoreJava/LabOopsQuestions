using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PStudent
    {
        int _rollNo;

        public PStudent(int rollNo)
        {
            this._rollNo = rollNo;
        }
        //ReadOnly Property
        public int rollNo
        {
            get 
            { 
                return _rollNo; 
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Roll number:");
            int rollNo = int.Parse(Console.ReadLine()!)  ;
            PStudent ps = new PStudent(rollNo);
            Console.WriteLine("Roll No: " + rollNo);
            //ps.rollNo = 105; Error because It Is Only a Read Only Property


            Console.ReadLine();

        }
    }
}
