
using System;

namespace LabOopsQuestions
{
    internal class Employeecon
    {
        static string? CompanyName;
        int empId;
        string? empName;
        static Employeecon()
        {
            CompanyName = "NareshIT";
            Console.WriteLine("Static constructor is called.");
        }
        Employeecon(int empId, string? empName)
        {
            this.empId = empId;
            this.empName = empName;

            Console.WriteLine("Non-static constructor is called for employee " + empId + ".");
        }

        public void Prints()
        {
            Console.WriteLine("Id : " + empId + ", Name : " + empName + ", Company : " + CompanyName);
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main method is called.");

            Employeecon e1 = new Employeecon(101, "Ravi");
            Employeecon e2 = new Employeecon(102, "Sita");
            Employeecon e3 = new Employeecon(103, "Kiran");

            e1.Prints();
            e2.Prints();
            e3.Prints();
        }
    }
}
