namespace LabOopsQuestions
{
    internal class RoomConOvl
    {
        int RoomNo;
        bool IsAc;

        public RoomConOvl()
        {

        }
        public RoomConOvl(int RoomNo, bool IsAc)
        {
            this.RoomNo = RoomNo;
            this.IsAc = IsAc;
        }
        public RoomConOvl(int RoomNo)
        {
            this.RoomNo = RoomNo;

        }
        public RoomConOvl(bool IsAc)
        {
            this.IsAc = IsAc;
        }

        public void Display()
        {
            Console.WriteLine($"Room no: {RoomNo}, Ac: {IsAc}");
        }

        static void Main(string[] args)
        {
            RoomConOvl obj1 = new RoomConOvl();
            RoomConOvl obj2 = new RoomConOvl(201);
            RoomConOvl obj3 = new RoomConOvl(true);
            RoomConOvl obj4 = new RoomConOvl(201,true);
            obj1.Display();
            obj2.Display();
            obj3.Display();
            obj4.Display();
        }

    }
}
