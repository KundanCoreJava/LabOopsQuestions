using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface IVechile
    {
        void Start();
        void Stop();
    }
    class Car1 : IVechile
    {
        public void Start()
        {
            Console.WriteLine("Car started.");
        }

        public void Stop()
        {
            Console.WriteLine("Car Stopped.");
        }
    }
    class TestIvechile
    {
        static void Main(string[] args)
        {
            Car1 car1 = new Car1();
            car1.Start();
            car1.Stop();
            
        }
    }
}
