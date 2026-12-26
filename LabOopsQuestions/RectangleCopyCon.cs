namespace LabOopsQuestions
{
    internal class RectangleCopyCon
    {
        int length;
        int breadth;

        public RectangleCopyCon(int length, int breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }

        public RectangleCopyCon( RectangleCopyCon rec)
        {
            length = rec.length;
            breadth = rec.breadth;
        }

        public void CalculateArea()
        {
            Console.WriteLine("Area :"+ length * breadth);
        }

        public void Display()
        {
            Console.WriteLine($"Length: {length} \nBreadth: {breadth}");
        }
        static void Main(string[] args)
        {
            RectangleCopyCon rec1 = new RectangleCopyCon(10, 5);
            rec1.Display();
            rec1.CalculateArea();

            Console.WriteLine();
            RectangleCopyCon rec2 = new RectangleCopyCon(rec1);
            rec2.Display();
            rec2.CalculateArea();

        }
    }
}
