//namespace LabOopsQuestions
//    {
//        internal class EvenOdd
//        {
//            public string CheckEvenOdd(int x)
//            {
//                if (x % 2 == 0)
//                {
//                    return "Even";
//                }
//                else
//                {
//                    return "Odd";
//                }
//            }

//            static void Main(string[] args)
//            {
//                EvenOdd obj = new EvenOdd();

//                string result1 = obj.CheckEvenOdd(12);
//                string result2 = obj.CheckEvenOdd(7);

//                Console.WriteLine("12 is " + result1);
//                Console.WriteLine("7 is " + result2);

//            Console.ReadLine();
//            }
//        }
//    }


using System;

namespace LabOopsQuestions
{
    internal class EvenOdd
    {
        public string CheckEvenOdd(int x)
        {
            return x % 2 == 0 ? "Even" : "Odd";
        }

        static void Main(string[] args)
        {
            EvenOdd obj = new EvenOdd();

            Console.WriteLine(obj.CheckEvenOdd(12));
            Console.WriteLine(obj.CheckEvenOdd(7));
        }
    }
}