namespace LabOopsQuestions
{
    internal class AccountConOvl
    {
        int AccountNo;
        double Balance;
        public AccountConOvl()
        {
        }
        public AccountConOvl(int accountNo, double balance)
        {
            AccountNo = accountNo;
            Balance = balance;
        }
        public AccountConOvl(double balance)
        {
            Balance = balance;
        }
        public AccountConOvl(int accountNo)
        {
            AccountNo = accountNo;
        }

        public void Display()
        {
            Console.WriteLine($"Account No:{AccountNo}, Balance:{Balance}");
        }
        static void Main(string[] args)
        {
            AccountConOvl obj1 = new AccountConOvl();
            AccountConOvl obj2 = new AccountConOvl(5001);
            AccountConOvl obj3 = new AccountConOvl(25000.5);
            AccountConOvl obj4 = new AccountConOvl(5001,2500.5);
            obj1.Display();
            obj2.Display();
            obj3.Display();
            obj4.Display();
        }
    }
}
