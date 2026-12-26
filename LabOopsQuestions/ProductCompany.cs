namespace LabOopsQuestions
{
    internal class ProductCompany
    {
        const string company = "ABC Traders";
        static int totalProducts;
        readonly int productId;
        int price;

        public ProductCompany(int productId, int price)
        {
            this.productId = productId;
            this.price = price;
            totalProducts = totalProducts + 1;
        }

        static void Main(string[] args)
        {
            ProductCompany p1 = new ProductCompany(1,500);
            ProductCompany p2 = new ProductCompany(2,750);
            ProductCompany p3 = new ProductCompany(3,900);

            Console.WriteLine("Company: " + company);
            Console.WriteLine("Product Id: " +  p1.productId + " Price: "+p1.price);
            Console.WriteLine("Product Id: " +  p2.productId + " Price: " + p2.price);
            Console.WriteLine("Product Id: " +  p3.productId + " Price: " + p2.price);
            Console.WriteLine("Total Prodcuts:"+totalProducts);

            Console.WriteLine("After price update");
            ProductCompany p4 = new ProductCompany(1, 600);
            ProductCompany p5 = new ProductCompany(2, 800);
            ProductCompany p6 = new ProductCompany(3, 950);

            Console.WriteLine("Product Id: " + p4.productId + " Price: " + p4.price);
            Console.WriteLine("Product Id: " + p5.productId + " Price: " + p5.price);
            Console.WriteLine("Product Id: " + p6.productId + " Price: " + p6.price);

        }
    }
}
