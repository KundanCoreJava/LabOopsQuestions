using System.Xml.Linq;

namespace LabOopsQuestions.@interface
{
    internal abstract class AbsEmployeeSal
    {
        public string name;
        public int id;

        public AbsEmployeeSal( string name, int id) 
        {
            this.name = name;
            this.id = id;
        }
        public void ShowDetails()
        {
            Console.WriteLine(name + " (" + id + ")");
        }
        public abstract double CalculateSalary();

    }

    class Manager : AbsEmployeeSal
    {
        double basic, bonus;

        public Manager(string Name, int Id, double basic, double bonus)
            : base(Name, Id)
        {
            this.basic = basic;
            this.bonus = bonus;
        }
        public override double CalculateSalary()
        {
            return basic + bonus;
        }
    }
    class Developer : AbsEmployeeSal
    {
        double basic;
        int overtime;

        public Developer(string Name, int Id, double basic, int overtime)
            : base(Name, Id)
        {
            this.basic = basic;
            this.overtime = overtime;
        }

        public override double CalculateSalary()
        {
            return basic + (overtime * 200);
        }
    }
    internal class Program123
    {
        static void Main(string[] args)
        {
            Manager m = new Manager("Ravi", 101, 40000, 5000);

            Developer d = new Developer("Anita", 102, 30000, 10);

            Console.Write("Manager: ");
            m.ShowDetails();
            Console.WriteLine("Salary = " + m.CalculateSalary());

            Console.Write("Developer: ");
            d.ShowDetails();
            Console.WriteLine("Salary = " + d.CalculateSalary());
        }
    }
}
