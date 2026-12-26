namespace LabOopsQuestions
{
    internal interface IEmployee1
    {
        void CalculateSalary();

    }
    class FullTimeemployee : IEmployee1
    {
        double MonthlySalary;

        public FullTimeemployee(double monthlySalary)
        {
            MonthlySalary = monthlySalary;
        }

        public void CalculateSalary()
        {
            Console.WriteLine("Annual salary " + (MonthlySalary*12));
        }
    }
    class TestIemployee
    {
        static void Main(string[] args)
        {
            FullTimeemployee obj = new FullTimeemployee(25000);
            obj.CalculateSalary();
        }
    }
}
