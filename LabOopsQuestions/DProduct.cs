using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DProduct
    {
        string? name;
        double? price;

        public DProduct(string? name, double? price)
        {
            this.name = name;
            this.price = price;
        }

        public void Deconstruct(out string? name, out double? price)
        {
            name = this.name;
            price = this.price;
        }

        static void Main(string[] args)
        {
            DProduct obj = new DProduct("saop", 25.5);
            var( name,  price) = obj;
            Console.WriteLine("Name: "+name+"\n"+"Price:"+price);


        }

    }
}
