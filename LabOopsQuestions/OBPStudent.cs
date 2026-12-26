
using System;

namespace LabOopsQuestions
{
    public class OBPStudent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Class { get; set; }

        static void Main(string[] args)
        {
            OBPStudent s1 = new OBPStudent
            {
                Id = 101,
                Name = "Raju",
                Class = 10
            };

            Console.WriteLine("Id: " + s1.Id);
            Console.WriteLine("Name: " + s1.Name);
            Console.WriteLine("Class: " + s1.Class);
        }
    }
}
