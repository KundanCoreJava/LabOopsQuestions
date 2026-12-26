
using System;

namespace LabOopsQuestions
{
    internal class PCustomer1RW
    {
        bool _status = false;
        double _balance = 5000;

        public bool status
        {
            get { return _status; }
            set { _status = value; }
        }

        public double balance
        {
            get
            {
                if (_status == true)
                {
                    return _balance;
                }
                else
                {
                    return 0;
                }
            }

            set
            {
                if (_status == true && value >= 500)
                {
                    _balance = value;
                }
            }
        }

        static void Main(string[] args)
        {
            PCustomer1RW obj = new PCustomer1RW();

            Console.WriteLine("Balance when status is in-active: " + obj.balance);

            obj.status = true;

            Console.WriteLine("Balance when status is active: " + obj.balance);

            obj.balance -= 4600;

            Console.WriteLine("Balance when transaction failed: " + obj.balance);

            obj.balance -= 4500;

            Console.WriteLine("Balance when transaction succeeded: " + obj.balance);
        }
    }
}
