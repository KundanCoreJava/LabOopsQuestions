using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }

    class Dog : Animal
    {
        public void Bark()
        {
            Console.WriteLine("Dog is barking");
        }
        static void Main(string[] args)
        {
            Dog g = new Dog();
            g.Bark();
            g.Eat();

            Animal p = new Animal();
            p.Eat();
           
           // p.Bark()  Error --> parent call instance cannot be acces the pure child member of the calss

        }
    }
}
