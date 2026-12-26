using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface INotification
    {
        void Send();

    }
    class EmailNotification : INotification
    {
        public void Send()
        {
            Console.WriteLine("Email notification sent.");
        }
    }
    class SmSNotification : INotification
    {
        public void Send()
        {
            Console.WriteLine("Sms notification sent.");
        }
    }

    class TestInotification
    {
        static void Main(string[] args)
        {
            EmailNotification obj1 = new EmailNotification();
            obj1.Send();

            SmSNotification obj2 = new SmSNotification();
            obj2.Send();
        }
    }
}
