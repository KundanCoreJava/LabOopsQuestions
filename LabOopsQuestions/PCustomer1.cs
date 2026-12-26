namespace LabOopsQuestions
{
    class PCustomer1
    {
        bool _status = false;
        string _name = "John";

        public bool Status
        {
            get { return _status; }
            set { _status = value; }
        }    

        public string name
        {
            get { return _name; }
            set 
            {
                if(_status == true)
                {
                    _name = value;
                }
            }
        }
        static void Main(string[] args)
        {
            PCustomer1 p1 = new PCustomer1();
            Console.WriteLine("Customer Name: " + p1.name);
            p1.name = "Smith";
            Console.WriteLine("Name when updated failed: " + p1.name);
            p1.Status = true;
            p1.name += " Smith";
            Console.WriteLine("Name when updated succeeded: " + p1.name);
        }
    }
}