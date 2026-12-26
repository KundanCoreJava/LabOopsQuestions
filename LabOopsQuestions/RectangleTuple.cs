using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class RectangleTuple
    {

        public(int length,int width,int perimeter) GetAreaPerimeter(int length,int width)
        {
            int perimeter=2*(length+width);
            return(length,width,perimeter);
        }
        static void Main(string[] args)
        {
            RectangleTuple obj= new RectangleTuple();
            var res = obj.GetAreaPerimeter(5, 10);
            Console.WriteLine(res.length);
            Console.WriteLine(res.width);
            Console.WriteLine(res.perimeter);
        }
    }
}
