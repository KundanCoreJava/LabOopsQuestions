using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Vechile
    {

        public Vechile() {
            Console.WriteLine("Vechicle constructor is called.");
        }
        public void Start()
        {
            Console.WriteLine("Vechile is startrd");
        }

        public void Stop()
        {
            Console.WriteLine("Vechile is stopped");
        }
    }

    class Car : Vechile
    {
        public Car()
        {
            Console.WriteLine("Car Constructor Called.");
        }

        public void Drive()
        {
            Console.WriteLine("Car is Driving");
        }
        public void Park()
        {
            Console.WriteLine("Car is Parked");
        }
        static void Main(string[] args)
        {
            Car c = new Car();
            c.Start();
            c.Stop();
            c.Drive();
            c.Park();
        }
    }
   
}
