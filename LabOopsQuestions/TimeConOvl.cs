namespace LabOopsQuestions
{
    internal class TimeConOvl
    {
        int hours;
        int minutes;
        int seconds;

        public TimeConOvl()
        {
        }
        public TimeConOvl(int hours)
        {
            this.hours = hours;
        }
        public TimeConOvl(int hours, int minutes)
        {
            this.hours = hours;
            this.minutes = minutes;
        }
        public TimeConOvl(int hours, int minutes, int seconds)
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }
        public void Display()
        {
            Console.WriteLine($"{hours}:{minutes}:{seconds}");
        }

        static void Main(string[] args)
        {
            TimeConOvl obj1 = new TimeConOvl();
            TimeConOvl obj2 = new TimeConOvl(10);
            TimeConOvl obj3 = new TimeConOvl(10,30);
            TimeConOvl obj4 = new TimeConOvl(10,30,45);

            obj1.Display();
            obj3.Display();
            obj3.Display();
            obj4.Display();
        }
    }
}
