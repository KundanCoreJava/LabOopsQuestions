namespace LabOopsQuestions
{
    internal class CompanyCon
    {
        static CompanyCon()
        {
            Console.WriteLine("Static Constructor is Called !");
        }
        CompanyCon()
        {

        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main Method Started !");

            Console.WriteLine("No Object is created, so the non-static constructor is not executed ! ");
        }
    }
}
