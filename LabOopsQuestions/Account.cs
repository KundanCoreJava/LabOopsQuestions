using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Account
    {
        static double InterestRate;
        int AccountNo;
        double Balance;

        static void Main(string[] args)
        {
            Account.InterestRate = 5;
            Account ac1 = new Account();
            ac1.AccountNo = 10001;
            ac1.Balance = 35000;

            Console.WriteLine("Interest Rate: " + Account.InterestRate);
            Console.WriteLine("Account No : " + ac1.AccountNo + ", Balance : " + ac1.Balance);
            Console.WriteLine("Account No : " + ac1.AccountNo + ", Balance : " + ac1.Balance);


            Account.InterestRate =8;;
            Account ac2 = new Account();
            ac2.AccountNo = 10002;
            ac2.Balance = 3500;
            Account.InterestRate = 8;
            Console.WriteLine("Interest Rate: " + Account.InterestRate);
            Console.WriteLine("Account No : " + ac2.AccountNo + ", Balance : " + ac2.Balance);
            Console.WriteLine("Account No : " + ac2.AccountNo + ", Balance : " + ac2.Balance);



        }
    }
}
