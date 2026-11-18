public class Program
{


    private static void Main(string[] args)
    {

        Action<string, decimal> action = (productName, price) =>
        {
            if (string.IsNullOrWhiteSpace(productName) || price < 0)
            {
                System.Console.WriteLine("Product name / price is invalid");
                return;
            }

            decimal priceAfterDiscount = price - (price * 0.10m);
            System.Console.WriteLine($"Product : {productName} , Price : {priceAfterDiscount}");
        };

        action("Tomato", 100);
        action("Potato", 50);
        action("Onion", 80);


    }
}