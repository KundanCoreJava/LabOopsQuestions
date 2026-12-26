namespace LabOopsQuestions
{
    internal class BankAccount
    {
        double balance;
        static double interest = 5;

        public void Deposit(double amount)
        {
            balance = balance + amount;
        }

        public void DisplayBalance()
        {
            double totalBalance = balance + (balance *  interest /100);
            Console.WriteLine("Account balance: "+totalBalance);

        }

        public static void ChangeInterestRate(double rate)
        {
            interest = rate;
        }

        static void Main(string[] args)
        {
            
            BankAccount account1 = new BankAccount();
            BankAccount account2 = new BankAccount();

            Console.Write("Deposit in Account 1: ");
            double amount1 = double.Parse(Console.ReadLine());

            Console.Write("Deposit in Account 2: ");
            double amount2 = double.Parse(Console.ReadLine());

            account1.Deposit(amount1);
            account2.Deposit(amount2);

            Console.WriteLine("\nInterest rate 5%:");

            account1.DisplayBalance();

            account2.DisplayBalance();

    
            Console.Write("\nNew interest rate: ");
            double newRate = double.Parse(Console.ReadLine());

            BankAccount.ChangeInterestRate(newRate);

            Console.WriteLine("\nInterest rate " + newRate + "%:");

            account1.DisplayBalance();
            account2.DisplayBalance();
        }
    }
}
