using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DelDemo
    {
        delegate void MsgDel(string m);
        public static void Show(string m)
        {
            Console.WriteLine("message: " + m);
        }
        static void Main(string[] args)
        {
            
            MsgDel msg = new MsgDel(Show); // or MsgDel msg = Show;
            msg("Welcome to delegate");
        }
    }
}
