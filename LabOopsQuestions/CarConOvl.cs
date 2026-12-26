namespace LabOopsQuestions
{
    internal class CarConOvl
    {
        string? Model;
        int Year;
        bool IsElectric;

        public CarConOvl()
        {

        }
        public CarConOvl(string Model,int Year,bool IsElectric)
        {
            this.Model = Model;
            this.Year = Year;
            this.IsElectric = IsElectric;
        }
        public CarConOvl(string Model)
        {
            this.Model=Model;
        }
        public CarConOvl(string Model, int Year)
        {
            this.Model=Model;
            this.Year = Year;
        }
        public void Display()
        {
            Console.WriteLine($"Model: {Model}, Year: {Year}, Electric: {IsElectric}");
        }

        static void Main(string[] args)
        {
            CarConOvl obj1 = new CarConOvl();
            CarConOvl obj2 = new CarConOvl("Swift");
            CarConOvl obj3 = new CarConOvl("Nexon",2022);
            CarConOvl obj4 = new CarConOvl("Tesla",2024,true);
            obj1.Display();
            obj2.Display();
            obj3.Display();
            obj4.Display();
        }
    }
}
