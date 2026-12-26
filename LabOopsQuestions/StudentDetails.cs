namespace LabOopsQuestions
{
    internal class StudentDetails
    {
        string? name;
        static string collageName = "ABC College";


        public void Display()
        {
            Console.WriteLine("Student Name:"+name);
            Console.WriteLine("College Name: "+collageName);
        }

        public static void print()
        {
            Console.WriteLine("College Name " + collageName);
        }
        static void Main(string[] args)
        {
            Console.Write("Enter Student name:");
            string? str = Console.ReadLine();

            StudentDetails obj = new StudentDetails();
            obj.name = str;
            obj.Display();

            StudentDetails.print();
            
        }
    }
}
