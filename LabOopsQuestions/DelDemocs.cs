using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    public delegate void AddDel(int x, int y);
    internal class DelDemocs
    {
        public void AddNums(int x, int y)
        {
            Console.WriteLine($"The sum of {x}, and is: {x + y}");
        }
        static void Main(string[] args)
        {
            DelDemocs obj = new DelDemocs();
            AddDel ad = obj.AddNums;
            ad(10, 20);
            ad(30,40);
            ad(50,60);
        }
    }
}
