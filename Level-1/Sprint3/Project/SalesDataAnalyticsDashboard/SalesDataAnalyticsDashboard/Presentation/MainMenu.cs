
namespace SalesDataAnalyticsDashboard.Presentation;

public class MainMenu
{
    private SalesMenu SM = null!;
    private CustomerMenu CM = null!;
    private ProductMenu PM = null!;
    private CategoryMenu CATM = null!;

    public MainMenu()
    {
        SM = new();
        CM = new();
        PM = new();
        CATM = new();
    }

    private void ShowSaleMenu()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("          SALES DATA ANALYTICS DASHBOARD");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        Console.WriteLine("  1. Sales Reports");
        Console.WriteLine("  2. Customer Analytics");
        Console.WriteLine("  3. Product Analytics");
        Console.WriteLine("  4. Category Analytics");
        Console.WriteLine("  0. Exit");
        Console.WriteLine("==================================================");
        Console.WriteLine();
    }

    public void Startup()
    {
        while (true)
        {
            Console.Clear();
            ShowSaleMenu();

            Console.Write("  Enter your choice: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 4)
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
                    SM.SalesReportMenu();
                    break;

                case 2:
                    CM.CustomerAnalyticsMenu();
                    break;

                case 3:
                    PM.ProductMenuOptions();
                    break;

                case 4:
                    CATM.CategoryMenuOptions();
                    break;
            }
        }
    }
}
