using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class NmberIn
    {
        int[]_data = new int [5];

        public int this[int index]
        {
            get {  return _data[index]; }
            set {  _data[index] = value; }
        }
        static void Main(string[] args)
        {
            NmberIn n = new NmberIn();
            for(int i = 0; i < 5; i++)
            {
                n[i] = (i + 1) * 10;
            }
            // Display values
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("n[" + i + "] = " + n[i]);
            }
        }
    }
}
