using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface IStudent
    {
        void DisplayDetails();
    }

    class Students21 : IStudent 
    {
        string name;
        int rollNo;

        public Students21(string name, int rollNo)
        {
            this.name = name;
            this.rollNo = rollNo;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Student Name: " + name + "\nRoll Number: " + rollNo);
        }
    }

    class TestIstudent
    {
        static void Main(string[] args)
        {
            //Console.Write("Enter student name:");   
            //string name = Console.ReadLine();
            //Console.Write("Enter roll number:");
            // int roll = int .Parse(Console.ReadLine());
            Students21 s1 = new Students21("Pooja", 101);
            s1.DisplayDetails();
        }
    }
}
