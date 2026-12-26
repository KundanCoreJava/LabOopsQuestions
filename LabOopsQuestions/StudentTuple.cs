using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class StudentTuple
    {
        public (string name,int age) GetStudent(string name,int age)
        {
            return (name,age);
        }
        static void Main(string[] args)
        {
            StudentTuple obj = new StudentTuple();
            var res = obj.GetStudent("Ravi", 56);
            Console.WriteLine(res.name);
            Console.WriteLine(res.age);

        }
    }
}
