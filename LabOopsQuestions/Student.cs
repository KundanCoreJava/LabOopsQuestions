using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Student
    {
        static string CollegeName = "ABC College";
        int StudentId;
        string? StudentName;

        public Student(int studentId, string? studentName)
        {
           this.StudentId = studentId;
            this.StudentName = studentName;
        }


        static void Main(string[] args)
        {
            Console.WriteLine("College Name :"+Student.CollegeName);   
            Student obj1 = new Student(1,"Anil");
            Console.WriteLine("Student Id : "+obj1.StudentId);
            Console.WriteLine("Student Name : "+obj1.StudentName);
            Console.WriteLine("College Name :"+Student.CollegeName);

            Console.WriteLine();

            Student obj2 = new Student(2, "Priya");
            Console.WriteLine("Student Id : " + obj2.StudentId);
            Console.WriteLine("Student Name : " + obj2.StudentName);
            Console.WriteLine("College Name :" + Student.CollegeName);
        }
    }
}
