namespace LabOopsQuestions
{
    public enum Days
    {
        Monday, Tuesday, Wednesday, Thursday, Friday
    }

    
    class TestDays
    {
        static void Main(string[] args)
        {
            Days d= Days.Monday;
            Days d1 = (Days)2;
            foreach (Days item in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine((int)item +" "+  (Days)item);
            }
            Console.WriteLine("Wednesday = " + d1);
            Console.WriteLine("Wednesday = " + (int)d1); 
        }
    }
}
