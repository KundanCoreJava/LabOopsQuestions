namespace LabOopsQuestions
{
    internal abstract class EmployeeAbs
    {
        public abstract double CalculateSalary();
    }

    class PermanentEmployees : EmployeeAbs
    {
        double basicSalary;
        double Allowance;

        public PermanentEmployees(double basicSalary, double Allowance)
        {
            
            this.basicSalary = basicSalary;
            this .Allowance = Allowance;
        }

        public override double CalculateSalary()
        {
            return basicSalary + Allowance;
        }
    }

    class ContractEmployee : EmployeeAbs
    {
        double hoursWorked;
        double hourRate;

        public ContractEmployee(double hoursWorked, double hourRate)
        {
            this .hoursWorked = hoursWorked;
            this .hourRate = hourRate;
        }
        public override double CalculateSalary()
        {
            return hoursWorked * hourRate;
        }
    }

    class TestEmployeeAbs
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Employee (Permanent/Contract): ");
            string type = Console.ReadLine();
            Console.WriteLine("Enter basic salary;");
            double basic = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter allowance :");
            double allowance = double.Parse(Console.ReadLine());
        }
    }
}
