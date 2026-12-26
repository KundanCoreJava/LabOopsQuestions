namespace LabOopsQuestions
{
    internal class AddThreeMatrix
    {

        int a,b,c,d;

        public AddThreeMatrix(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        public override string ToString()
        {
            return a + "  " + b + "\n" + c + "  " + d + "\n";
        }

        public static AddThreeMatrix operator +(AddThreeMatrix m1, AddThreeMatrix m2)
        {
            AddThreeMatrix m = new AddThreeMatrix(m1.a + m2.a, m1.b + m2.b, m1.c + m2.c, m1.d + m2.d);
            return m;
        }
    }
}
