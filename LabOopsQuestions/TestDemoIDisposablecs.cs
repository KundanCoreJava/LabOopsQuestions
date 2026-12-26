using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class TestDemoIDisposablecs 
    {
        static void Main(string[] args)
        {
            DisposeDemo1 d1 = new DisposeDemo1();
            Console.WriteLine("Objected Created ");
            d1.Dispose();
        }
    }
}
