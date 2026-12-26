namespace LabOopsQuestions
{
    internal class StudentReadonly
    {
        
        readonly int rollNo;
        int marks;
        public StudentReadonly(int rollNo,int marks)
        {
            this.rollNo = rollNo;
            this.marks = marks;
         
        }
        static void Main(string[] args)
        {
            StudentReadonly s1 =new StudentReadonly(101,65);
            StudentReadonly s2 = new StudentReadonly(102, 80);

            Console.WriteLine("Roll No: "+s1.rollNo + " Marks: "+s1.marks);
            Console.WriteLine("Roll No: " + s2.rollNo + " Marks: " + s2.marks);
            s1.marks = 90;
            s2.marks = 95;
            Console.WriteLine("After modicication");
            Console.WriteLine("Roll No: " + s1.rollNo + " Marks: " + s1.marks);
            Console.WriteLine("Roll No: " + s2.rollNo + " Marks: " + s2.marks);

        }
    }
}
