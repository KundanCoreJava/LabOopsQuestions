
using System;

namespace LabOopsQuestions
{
    internal class CParametrizedInPersonCon
    {
        int id;
        string? name;
        long Phone;
        string? Address;

        public CParametrizedInPersonCon(int id, string? name, long phone, string? address)
        {
            this.id = id;
            this.name = name;
            Phone = phone;
            Address = address;

            Console.WriteLine("CParametrizedInPersonCon is Called: " + name);
        }
    }

    class Student1 : CParametrizedInPersonCon
    {
        public int Class;
        public string Section;
        public double Marks;
        public int Fees;

        public Student1(int Id, string Name, long Phone, string Address,
                       int Class, string Section, double Marks, int Fees)
            : base(Id, Name, Phone, Address)
        {
            this.Class = Class;
            this.Section = Section;
            this.Marks = Marks;
            this.Fees = Fees;

            Console.WriteLine("Student constructor is called: Class "
                              + Class + ", Section " + Section);
        }
    }

    class TestProgram
    {
        static void Main()
        {
            Student1 s = new Student1(1, "Ravi", 9876543210,
                                    "Hyderabad", 10, "A", 85.5, 12000);
        }
    }
}
