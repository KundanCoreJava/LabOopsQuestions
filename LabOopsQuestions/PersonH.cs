
using System;

namespace LabOopsQuestions
{
    internal class PersonH
    {
        public int Id;
        public string? Name;
        public long Phone;
        public string? Address;
    }

    class StudentH : PersonH
    {
        public int Class;
        public string? Section;
        public double Marks;
        public int Fees;

        public void Display()
        {
            Console.WriteLine("--- Student ---");
            Console.WriteLine("Id: " + Id + ", Name: " + Name +
                ", Phone: " + Phone + ", Address: " + Address);

            Console.WriteLine("Class: " + Class + ", Section: " + Section +
                ", Marks: " + Marks + ", Fees: " + Fees);
        }
    }

    class Staff : PersonH
    {
        public string? Designation;
        public int Salary;
    }

    class TeachingH : Staff
    {
        public string Subject;
        public string Qualification;

        public void Display()
        {
            Console.WriteLine("--- Teaching Staff ---");
            Console.WriteLine("Id: " + Id + ", Name: " + Name +
                ", Phone: " + Phone + ", Address: " + Address);

            Console.WriteLine("Designation: " + Designation +
                ", Salary: " + Salary + ", Subject: " + Subject +
                ", Qualification: " + Qualification);
        }
    }

    class NonTeaching : Staff
    {
        public string? Dname;
        public int MgrId;

        public void Display()
        {
            Console.WriteLine("--- Non-Teaching Staff ---");
            Console.WriteLine("Id: " + Id + ", Name: " + Name +
                ", Phone: " + Phone + ", Address: " + Address);

            Console.WriteLine("Designation: " + Designation +
                ", Salary: " + Salary + ", Dname: " + Dname +
                ", MgrId: " + MgrId);
        }
    }

    class Program12
    {
        static void Main()
        {
            // Student Object
            StudentH s = new StudentH();

            s.Id = 1;
            s.Name = "Ravi";
            s.Phone = 9876543210;
            s.Address = "Hyderabad";
            s.Class = 10;
            s.Section = "A";
            s.Marks = 85.5;
            s.Fees = 12000;

            // Teaching Object
            TeachingH t = new TeachingH();

            t.Id = 101;
            t.Name = "Anita";
            t.Phone = 9123456780;
            t.Address = "Warangal";
            t.Designation = "Lecturer";
            t.Salary = 50000;
            t.Subject = "Maths";
            t.Qualification = "MSc";

            // NonTeaching Object
            NonTeaching n = new NonTeaching();

            n.Id = 201;
            n.Name = "Kiran";
            n.Phone = 9988776655;
            n.Address = "Hyderabad";
            n.Designation = "Clerk";
            n.Salary = 30000;
            n.Dname = "Accounts";
            n.MgrId = 101;

            // Display Details
            s.Display();

            Console.WriteLine();

            t.Display();

            Console.WriteLine();

            n.Display();
        }
    }
}
