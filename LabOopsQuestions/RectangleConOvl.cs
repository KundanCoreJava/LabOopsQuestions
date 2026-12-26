namespace LabOopsQuestions
{
    internal class RectangleConOvl
    {
        double length;
        double width;
        public RectangleConOvl()
        {
            length = 1;
            width = 1;
        }
        public RectangleConOvl(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public RectangleConOvl(double value)
        {
            this.width = value;
            this.length = value;
        }

        public double ClacArea()
        {
            return length * width;
        }
        static void Main(string[] args)
        {
            RectangleConOvl obj1 = new RectangleConOvl();
            Console.WriteLine("Area is: " + obj1.ClacArea());
            RectangleConOvl obj2 = new RectangleConOvl(5);
            Console.WriteLine("Area is: " + obj2.ClacArea());
            RectangleConOvl obj3 = new RectangleConOvl(6,4);
            Console.WriteLine("Area is: " + obj3.ClacArea());
        }
    }
}
