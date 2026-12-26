namespace LabOopsQuestions
{
    public enum PriorityLevel
    {
        Low, Medium, High
    }

    class Ticket
    {
        PriorityLevel _P = PriorityLevel.Low;
        public PriorityLevel P
        {
            get {  return _P; }
            set { _P = value; }
        }

        static void Main(string[] args)
        {
            Ticket t = new Ticket();
            Console.WriteLine("Default priority:"+t.P);
            Console.Write("Enter prority number(0-2):");
            int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Priority " + (PriorityLevel)n);
        }
    }
}