namespace LabOopsQuestions
{
    internal class Employee
    {
        static string? companyName;
        int empid;
        string? EmpNme;
        static void Main(string[] args)
        {
            Employee.companyName = "NareshIT";
            Console.WriteLine();
            Employee obj1 = new Employee();
            obj1.empid = 101;
            obj1.EmpNme = "Ravi";

        
            Employee obj2 = new Employee();
            obj2.empid = 102;
            obj2.EmpNme = "Sita";

            Console.WriteLine("Company Name : " + Employee.companyName);
            Console.WriteLine("Employee Id   : " + obj1.empid);
            Console.WriteLine("Employee Name : " + obj1.EmpNme);
            Console.WriteLine();
            Console.WriteLine("Company Name : " + Employee.companyName);
            Console.WriteLine("Employee Id   : " + obj2.empid);
            Console.WriteLine("Employee Name : " + obj2.EmpNme);


        }
    }
}







