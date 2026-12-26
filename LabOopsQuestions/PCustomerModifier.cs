using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class PCustomerModifier
    {
        string _state = "Karnataka";

        public string state
        {
            get {return _state;}

            private set {  _state = value;}
        }

        public void ChangeState(string s)
        {
            state = s;
        }

        static void Main(string[] args)
        {
            PCustomerModifier pc = new PCustomerModifier();
            Console.WriteLine("State: " + pc.state);
            Console.WriteLine("Enter new state: ");
            string state = Console.ReadLine();
            pc.ChangeState(state);

            Console.WriteLine("State: " + pc.state);
          
            
        }
    }
}
