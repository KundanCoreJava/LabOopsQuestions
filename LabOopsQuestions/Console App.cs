
using System;

namespace LabOopsQuestions
{
    class Students
    {
    }

    class Teaching
    {
    }

    class Programs
    {
        static void Main()
        {
            // Creating objects
            Students s1 = new Students();
            Students s2 = new Students();
            Teaching t1 = new Teaching();

            // GetType()
            Console.WriteLine(s1.GetType());
            Console.WriteLine(s2.GetType());
            Console.WriteLine(t1.GetType());

            // ToString()
            Console.WriteLine(s1.ToString());

            // Equals()
            Console.WriteLine(s1.Equals(s2));
            Console.WriteLine(s1.Equals(s1));
        }
    }
}
