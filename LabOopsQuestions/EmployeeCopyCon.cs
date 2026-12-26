namespace LabOopsQuestions
{
    internal class EmployeeCopyCon
    {
        int empId;
        string? empName;
        double salary;

        public EmployeeCopyCon(int empid, string? empName, double salary)
        {
            this.empId = empid;
            this.empName = empName;
            this.salary = salary;
        }

        public EmployeeCopyCon(EmployeeCopyCon em)
        {
            empId = em.empId;
            empName = em.empName;
            salary = em.salary;
        }

        public double IncreaseSalary(double amount)
        {
            salary = salary + amount;
            return salary;
        }
        public void Display()
        {
            Console.WriteLine($"Employee Id: {empId}, \nEmployee Name:{empName} \nSalary: {salary} ");
        }
        static void Main(string[] args)
        {
            EmployeeCopyCon obj1 = new EmployeeCopyCon(1, "kiran", 30000);
            obj1.Display();
            EmployeeCopyCon obj2 = new EmployeeCopyCon(obj1);
            obj2.IncreaseSalary(5000);
            obj2.Display();

        }
    }
}















