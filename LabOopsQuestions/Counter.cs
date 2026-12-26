namespace LabOopsQuestions
{
    internal class Counter
    {
        static int count = 0;
        public Counter() {
            count++;

            Console.WriteLine("Object created so far: " + count);
        }
        static void Main(string[] args)
        {
            Counter obj1 = new Counter();
            Counter obj2 = new Counter();
            Counter obj3 = new Counter();
            Console.WriteLine("Total object created " + count);
        }
    }
}
