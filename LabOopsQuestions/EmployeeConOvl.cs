namespace LabOopsQuestions
{
    internal class EmployeeConOvl
    {
        int EmpId;
        string? EmpName;
        double salary;
        
        public EmployeeConOvl() 
        { 
        }
        public EmployeeConOvl(int empId, string? empName, double salary)
        {
            this.EmpId = EmpId;
            this.EmpName = EmpName;
            this.salary = salary;
        }
        public EmployeeConOvl(int empId)
        {
            this.EmpId = empId;
        }
            public EmployeeConOvl(int empId, string? empName)
        {
            this.EmpId = empId;
            this.EmpName = empName;
        }

        public void Display()
        {
            Console.WriteLine($"Id: {EmpId} , Name: {EmpName} Salary:{salary}");
        }

        static void Main(string[] args)
        {
            EmployeeConOvl obj1 = new EmployeeConOvl();
            obj1.Display();
            EmployeeConOvl obj2 = new EmployeeConOvl(1);
            obj1.Display();
            EmployeeConOvl obj3 = new EmployeeConOvl(2,"Karan");
            obj1.Display();
            EmployeeConOvl obj4 = new EmployeeConOvl(3,"Anil",4500);
            obj1.Display();
        }
    }
    }
