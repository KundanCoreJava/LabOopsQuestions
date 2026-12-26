namespace LabOopsQuestions
{
    internal class Product
    {
        static int TotalProducts;
        int ProductId;
           public Product(int id)
        {
            id = ProductId;
            TotalProducts++;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Total Products before creating instances " + TotalProducts);
            Product p1 = new Product(101);
            Product p2 = new Product(102);
            Product p3 = new Product(103);
            Console.WriteLine("Total Products After creating instances " + TotalProducts);
        }
    }
}
