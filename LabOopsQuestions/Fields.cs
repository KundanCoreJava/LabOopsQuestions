namespace LabOopsQuestions
{
    internal class Fields
    {
        static int y = 200;

        const float pi = 3.14f;
        static void Main(string[] args)
        {
            y = 500;
            Console.WriteLine("static field Y is : " +y);
            Console.WriteLine("Constant field pi is: "+pi);
            Console.WriteLine("Modified static field y is: "+y);
        }
    }

}
