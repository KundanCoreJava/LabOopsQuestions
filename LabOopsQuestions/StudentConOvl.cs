using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class StudentConOvl
    {
        int roll;
        string? Name;
        public StudentConOvl()
        {

        }
        public StudentConOvl(int roll) 
        {
            this.roll = roll;
        }
        public StudentConOvl(string Name)
        {
            this.Name = Name;
        }
        public StudentConOvl(int roll, string Name)
        {
            this.roll = roll;
            this.Name = Name;
        }

        public void Display()
        {
            Console.WriteLine($"RollNo:{roll}, Name:{Name}");
        }
        static void Main(string[] args)
        {
            StudentConOvl obj1 = new StudentConOvl();
            StudentConOvl obj2 = new StudentConOvl(101);
            StudentConOvl obj3 = new StudentConOvl("Ravi");
            StudentConOvl obj4 = new StudentConOvl(102, "Sita");
            obj1.Display();
            obj2.Display();
            obj3.Display();
            obj4.Display();
        }
    }
}
