namespace LabOopsQuestions
{
    internal class DelDemo1cs
    {
        public void AddNums(int x, int y, int z)
        {
            Console.WriteLine($"The sum of {x}, {y}, and {z} is: {x + y + z}");
        }

        public static string sayHello(string name)
        {
            return $"Hello, {name}!";
        }

        static void Main(string[] args)
        {
            DelDemo1cs obj = new DelDemo1cs();
            CalculateDelegate cd = obj.AddNums;
            cd(10, 20, 30); cd(40, 50, 60); cd(70, 80, 90);

            WishDelegate wd = sayHello;
            Console.WriteLine(wd("Alice"));
            Console.WriteLine(wd("Bob"));
            Console.WriteLine(wd("Charlie"));

            Console.ReadLine();
        }
    }
}
