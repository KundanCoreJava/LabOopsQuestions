namespace LabOopsQuestions
{
    internal class Fields1
    {
        int x;
        static int y = 200;
        const float pi = 3.14f;
        readonly bool flag;
        public Fields1(bool flag)
        {
           this.flag = flag;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Static field y is: " +y);
            Console.WriteLine("Constant field pi is: " +pi);
            y = 500;
            Console.WriteLine("Modified Non-Static field y is:"+y);

            Console.WriteLine("----------------------------------------------");
            Fields1 s1 = new Fields1(true);
            Fields1 s2 = new Fields1(false);
            s1.x = 50;
            s2.x = 150;
            Console.WriteLine("Non-Static Fields: "+ s1.x +" "+ s2.x);
            Console.WriteLine("ReadOnly Fields:"+ s1.flag + " "+s2.flag);
            s1.x = 100;
            s2.x = 300;
            Console.WriteLine("Modified Non-Static Fields: " + s1.x + " " + s2.x);

        }
    }
}
