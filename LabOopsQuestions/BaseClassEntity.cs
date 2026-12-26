using System.Xml.Linq;

namespace LabOopsQuestions
{
    internal class BaseClassEntity
    {
        int id;
        string? name;
        string? Address;
        long  PhoneNo;


        public void Display()
        {
            Console.WriteLine("===== PERSON DETAILS =====");
            Console.WriteLine("Id      : " + id);
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Address : " + Address);
            Console.WriteLine("Phone   : " + PhoneNo);
        }
        static void Main(string[] args)
        {
            BaseClassEntity s1 = new BaseClassEntity();
            s1.id = 101;
            s1.name = "Ravi Kumar";
            s1.Address = "Hyderabd";
            s1.PhoneNo = 9876543210;

            s1.Display();
        }

    }
}
