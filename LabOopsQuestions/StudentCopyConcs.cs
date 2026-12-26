namespace LabOopsQuestions
{
    internal class StudentCopyConcs
    {
        int studentId;
        string? studentName;
        int marks;
         public StudentCopyConcs(int studentId, string? studentName, int marks)
        {
            this.studentId = studentId;
            this.studentName = studentName;
            this.marks = marks;
        }
        public StudentCopyConcs(StudentCopyConcs sc)
        {
            studentId= sc.studentId;
            studentName= sc.studentName;
            marks= sc.marks;
        }
        public void Display()
        {
            Console.WriteLine($"Enter student Id :{studentId}\nEnter Student Name :{studentName}\nEnter Marks:{marks}");
        }
        static void Main(string[] args)
        {
           StudentCopyConcs sc1=new StudentCopyConcs(101,"ravi",85);
            sc1.Display();
            StudentCopyConcs sc2=new StudentCopyConcs(sc1);
            sc2.Display();

        }

    }
}
