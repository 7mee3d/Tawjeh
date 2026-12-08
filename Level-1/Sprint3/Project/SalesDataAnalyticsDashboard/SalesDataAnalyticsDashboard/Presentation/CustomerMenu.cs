
using SalesDataAnalyticsDashboard.Services;

namespace SalesDataAnalyticsDashboard.Presentation;

public class CustomerMenu
{
    CustomerAnalyticsService service = new();

    public void CustomerAnalyticsMenu()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("============= CUSTOMER ANALYTICS =============");
            Console.WriteLine();
            Console.WriteLine("1. Revenue Per Customer");
            Console.WriteLine("2. Customers Without Purchases");
            Console.WriteLine();
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("==============================================");
            Console.Write("Select an option: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 2)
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
                    DisplayRevenuePerCustomer();
                    break;

                case 2:
                    DisplayCustomersWithoutPurchases();
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    private void DisplayRevenuePerCustomer()
    {
        var customers = service.GetRevenuePerCustomer();

        Console.WriteLine("\n============= REVENUE PER CUSTOMER =============\n");
        Console.WriteLine($"{"Customer",-15} | {"Total Revenue",15}");
        Console.WriteLine("-----------------------------------------------");

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.CustomerName,-15} | {customer.TotalRevenue,15:N0}");
        }
    }

    private void DisplayCustomersWithoutPurchases()
    {
        var customers = service.GetCustomersWithoutPurchases();

        Console.WriteLine("\n========= CUSTOMERS WITHOUT PURCHASES =========\n");
        Console.WriteLine($"{"Customer ID",-11} | {"Customer Name"}");
        Console.WriteLine("-----------------------------------");

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.Id,-11} | {customer.Name}");
        }

        Console.WriteLine($"\nTotal Customers Without Purchases: {customers.Count()}");
    }
}
