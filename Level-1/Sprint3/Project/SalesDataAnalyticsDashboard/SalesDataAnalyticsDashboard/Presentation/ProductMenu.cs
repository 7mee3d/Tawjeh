
using SalesDataAnalyticsDashboard.Services;

namespace SalesDataAnalyticsDashboard.Presentation;

public class ProductMenu
{
    ProductAnalyticsService service = new();

    public void ProductMenuOptions()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("============= PRODUCT ANALYTICS =============");
            Console.WriteLine();
            Console.WriteLine("1. Top-Selling Products");
            Console.WriteLine();
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("==============================================");
            Console.Write("Select an option: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 1)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;

                case 1:
                    DisplayTopSellingProducts();
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    private void DisplayTopSellingProducts()
    {
        var products = service.GetTopSellingProducts();

        Console.WriteLine("\n============= TOP-SELLING PRODUCTS =============\n");
        Console.WriteLine($"{"Product",-20} | {"Quantity Sold",15}");
        Console.WriteLine("-----------------------------------------------");

        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.ProductName,-20} | {product.QuantitySold,15}"
            );
        }
    }
}

