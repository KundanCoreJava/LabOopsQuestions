namespace LabOopsQuestions
{
    internal class TestAddThreeMatrix
    {
        static void Main(string[] args)
        {
            AddThreeMatrix M1 = new AddThreeMatrix(10, 9, 8, 7);
            AddThreeMatrix M2 = new AddThreeMatrix(5,4,3,2);
            AddThreeMatrix M3 = new AddThreeMatrix(1,1,1,1);
            AddThreeMatrix expected = new AddThreeMatrix(16,14,12,16);
            AddThreeMatrix result = M1 + M2 + M3;
            Console.WriteLine(result);
       
            if (result == expected)
            {
                Console.WriteLine("Addition is correct.");
            }
            else
            {
                Console.WriteLine("Addition is incorrect.");
            }

        }
    }
}
