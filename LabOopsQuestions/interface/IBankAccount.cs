using System;

namespace LabOopsQuestions
{
    internal interface IBankAccount
    {
        void Deposit();
        void CheckBalance();
    }

    class SavingAccount1 : IBankAccount
    {
        double OpeningBalance;
        double DepositAmount;
        double balance;

        public SavingAccount1(double openingBalance, double depositAmount)
        {
            this.OpeningBalance = openingBalance;
            this.DepositAmount = depositAmount;
            balance = OpeningBalance;
        }

        public void Deposit()
        {
            balance = balance + DepositAmount;
        }

        public void CheckBalance()
        {
            Console.WriteLine("Current Balance: " + balance);
        }
    }

    internal class TestBank
    {
        static void Main(string[] args)
        {
            Console.Write("Enter opening balance: ");
            double openingBalance = double.Parse(Console.ReadLine());

            Console.Write("Enter deposit amount: ");
            double depositAmount = double.Parse(Console.ReadLine());

            SavingAccount1 sa = new SavingAccount1(openingBalance, depositAmount);

            sa.Deposit();
            sa.CheckBalance();
        }
    }
}
