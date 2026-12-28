using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal abstract class AbstractAnimal
    {
        public AbstractAnimal()
        {
            Console.WriteLine("AbstractAnimal Constructor");
        }
        public abstract void AnimalSound();
    }

    class Dog1 : AbstractAnimal
    {
        //public dog()
        //{
        //    Console.WriteLine("Dog Constructor");
        //}
        public override void AnimalSound()
        {
            Console.WriteLine("Dog barks");
        }
        static void Main(string[] args)
        {
            Dog1 d = new Dog1();
            d.AnimalSound();
        }
    }
}
