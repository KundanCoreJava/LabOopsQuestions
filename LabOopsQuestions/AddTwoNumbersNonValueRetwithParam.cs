namespace LabOopsQuestions
{
    internal class AddTwoNumbersNonValueRetwithParam
    {
        public void Add(int a,int b)
        {
            int c = a + b;
            Console.WriteLine("Sum is:"+c);
        }

        static void Main(string[] args)
        {
            AddTwoNumbersNonValueRetwithParam obj = new AddTwoNumbersNonValueRetwithParam();
            obj.Add(50,35);

            Console.ReadLine();
        }
    }
}
