namespace LabOopsQuestions
{
    internal class Result
    {
        const int passMarks = 35;

        static void Main(string[] args)
        {
            int marks = 72;
            Console.WriteLine("Marks: " + marks);
            Console.WriteLine("Pass Marks: " + passMarks);
            if (marks>=passMarks)
            {
                Console.WriteLine("Result: Pass");
            }
            else
            {
                Console.WriteLine("Result: Fail");
            }
        }
    }
}
