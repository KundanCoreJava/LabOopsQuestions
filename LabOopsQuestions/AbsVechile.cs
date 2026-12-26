//using System.Threading.Channels;
//namespace LabOopsQuestions
//{
//    abstract class Vehicle
//    {
//        public string Name;

//        public Vehicle(string Name)
//        {
//            this.Name = Name;
//        }

//        public void Start()
//        {
//            Console.WriteLine(Name + " is starting");
//        }
//        public abstract void FuelType();
//    }

//    class Car : Vehicle
//    {
//        public Car(string Name) : base(Name)
//        {
//        }

//        public override void FuelType()
//        {
//            Console.WriteLine(Name + " uses Petrol");
//        }
//    }

//    class ElectricBike : Vehicle
//    {
//        public ElectricBike(string Name) : base(Name)
//        {
//        }

//        public override void FuelType()
//        {
//            Console.WriteLine(Name + " uses Electricity");
//        }
//    }

//    class TestVehicle
//    {
//        static void Main()
//        {
//            Console.Write("Enter car name: ");
//            string carName = Console.ReadLine();

//            Console.Write("Enter bike name: ");
//            string bikeName = Console.ReadLine();

//            Car c = new Car(carName);
//            ElectricBike b = new ElectricBike(bikeName);

//            c.Start();
//            c.FuelType();

//            b.Start();
//            b.FuelType();
//        }
//    }
//}