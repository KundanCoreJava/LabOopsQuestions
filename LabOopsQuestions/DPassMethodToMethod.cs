using System.Threading.Channels;

namespace LabOopsQuestions
{
    //internal class DPassMethodToMethod
    //{
    //    public static void PrintNumbers(int[] numbers, CheckDelegate cd)
    //    {
    //        foreach (int n in numbers)
    //        {
    //            if (cd(n))
    //            {
    //                Console.WriteLine(n);
    //            }
    //        }
    //    }
    //    public static bool IsEven(int n)
    //    {
    //        return n % 2 == 0;
    //    }
    //    static void Main(string[] args)
    //    {
    //        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    //        PrintNumbers(numbers, IsEven);

    //        Console.ReadLine();

    //    }
    //}
        internal class DPassMethodToMethod
        {
            public delegate bool CheckDelegate(int n);

            public static void PrintNumbers(int[] numbers, CheckDelegate cd)
            {
                foreach (int n in numbers)
                {
                    if (cd(n))
                    {
                        Console.WriteLine(n);
                    }
                }
            }

            static void Main(string[] args)
            {
                int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

                PrintNumbers(numbers, delegate (int n)
                {
                    return n % 2 == 0;
                });

                Console.ReadLine();
            }
        }
    }
