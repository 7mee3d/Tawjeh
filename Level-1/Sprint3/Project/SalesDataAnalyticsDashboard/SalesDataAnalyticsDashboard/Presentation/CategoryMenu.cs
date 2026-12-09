
using SalesDataAnalyticsDashboard.Services;

namespace SalesDataAnalyticsDashboard.Presentation;

public class CategoryMenu
{
    CategoryAnalyticsService service = new();

    public void CategoryMenuOptions()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("============= CATEGORY ANALYTICS =============");
            Console.WriteLine();
            Console.WriteLine("1. Sales Grouped By Category");
            Console.WriteLine();
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("===============================================");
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
                    DisplaySalesByCategory();
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    private void DisplaySalesByCategory()
    {
        var categories = service.GetSalesByCategory();

        Console.WriteLine("\n============= SALES BY CATEGORY =============\n");
        Console.WriteLine(
            $"{"Category",-15} | {"Sales Count",-12} | {"Quantity",-10} | {"Revenue",12}"
        );
        Console.WriteLine(new string('-', 65));

        foreach (var category in categories)
        {
            Console.WriteLine(
                $"{category.CategoryName,-15} | {category.SalesCount,-12} | {category.QuantitySold,-10} | {category.TotalRevenue,12:N0}"
            );
        }
    }
}
