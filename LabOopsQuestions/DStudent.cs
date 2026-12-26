using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DStudent
    {
        int? id;
        string? name;
        double? marks;

        public DStudent(int? id, string? name, double? marks)
        {
            this.id = id;
            this.name = name;
            this.marks = marks;
        }

        public void Deconstruct(out int? id, out string? name, out double? marks)
        {
            id = this.id;
            name = this.name;
            marks = this.marks;
        }

        static void Main(string[] args)
        {
            Console.Write("Enter id:");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter name:");
            string name = Console.ReadLine();
            Console.Write("Enter marks:");
            double? marks = double.Parse(Console.ReadLine());
            DStudent obj = new DStudent(id,name,marks);
            var(sid,sname,smarks) = obj;

            Console.WriteLine("id: " + sid);
            Console.WriteLine("Name: " + sname);
            Console.WriteLine("Marks: " + smarks);
        }
    }
}
