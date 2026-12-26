namespace LabOopsQuestions
{
    internal class PLoginW
    {
        string? _Password;

        public string Password
        {
            set { _Password = value; }
        }
        public void Check(string pwd)
        {
            if(_Password == pwd)
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Wrong password");
            }
        }
        static void Main(string[] args)
        {
            PLoginW pl = new PLoginW();
            pl._Password = "abc123";

            pl.Check("abc123");
            pl.Check("xyz");
        }

    }
}
