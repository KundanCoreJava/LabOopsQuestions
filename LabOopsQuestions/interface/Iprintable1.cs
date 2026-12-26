using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace LabOopsQuestions.@interface
{
    internal interface Iprintable1
    {
        void Print();
    }

    class Report : Iprintable1
    {
        public void Print()
        {
            Console.WriteLine("Report is printing");
        }
    }

    class TestIprintable
    {
        static void Main(string[] args)
        {
            Report r = new Report();
            r.Print();
            Console.ReadLine();
        }
    }
}
