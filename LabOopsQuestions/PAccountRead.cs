using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PAccountRead
    {
        bool _status ;
        double _balance;

        public PAccountRead()
        {
            _status = false;
            _balance = 5000;
        }
        public bool Status
        {
            get { return _status; }
            set { _status = value; }
        }
        public double Balance
        {
            get
            {
                if(_status == true)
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
                if(_status == true && value >= 500)
                {
                    _balance = value;
                }
            }
        }

        static void Main(string[] args)
        {
           PAccountRead pa = new PAccountRead();
            Console.WriteLine("Balance (Status false): " + pa.Balance);
            pa.Status = true;
            Console.WriteLine("Balance (Status true): " + pa.Balance);
            pa.Balance = 300;
            Console.WriteLine("After setting 300: " + pa.Balance);

            pa.Balance = 8000;
            Console.WriteLine("After setting 8000: " + pa.Balance);
        }

    }
}
