
using SalesDataAnalyticsDashboard.Models;
using SalesDataAnalyticsDashboard.Services;

namespace SalesDataAnalyticsDashboard.Presentation;

public class SalesMenu
{
    private readonly SalesReportService _service = new();

    public void SalesReportMenu()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("============== SALES REPORTS ==============");
            Console.WriteLine();
            Console.WriteLine("1. Display Sales With Customer and Product Information");
            Console.WriteLine("2. Highest-Value and Lowest-Value Sales");
            Console.WriteLine("3. Sort Sales Reports");
            Console.WriteLine("4. Sales Pagination");
            Console.WriteLine("5. Search & Filtering");
            Console.WriteLine("6. Revenue Statistics");
            Console.WriteLine();
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("============================================");
            Console.Write("Select an option: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 6)
            {
                Console.WriteLine("Invalid choice.");
                WaitForUser();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;

                case 1:
                    ShowSalesReport();
                    break;

                case 2:
                    DisplayHighestAndLowestSales();
                    break;

                case 3:
                    SortSalesReportMenu();
                    break;

                case 4:
                    DisplaySalesPagination();
                    break;

                case 5:
                    SearchAndFilteringMenu();
                    break;

                case 6:
                    DisplayRevenueStatistics();
                    break;
            }

            WaitForUser();
        }
    }

    private void ShowSalesReport()
    {
        var salesReport = _service.GetSalesReport();

        Console.WriteLine("\n================ SALES REPORT ================");

        DisplaySales(salesReport);
    }

    private void DisplayHighestAndLowestSales()
    {
        var highestSale = _service.GetHighestValueSale();
        var lowestSale = _service.GetLowestValueSale();

        if (highestSale is null || lowestSale is null)
        {
            Console.WriteLine("\nNo sales available.");
            return;
        }

        Console.WriteLine("\n========= HIGHEST-VALUE SALE =========");
        DisplaySaleDetails(highestSale);

        Console.WriteLine("\n========= LOWEST-VALUE SALE =========");
        DisplaySaleDetails(lowestSale);
    }

    private void DisplaySaleDetails(SalesReport sale)
    {
        Console.WriteLine($"Sale ID: {sale.SaleId}");
        Console.WriteLine($"Customer: {sale.customer}");
        Console.WriteLine($"Product: {sale.Product}");
        Console.WriteLine($"Quantity: {sale.Quantity}");
        Console.WriteLine($"Date: {sale.Date:yyyy-MM-dd}");
        Console.WriteLine($"Revenue: {sale.Revenue:N2}");
    }

    // Search & Filtering

    private void SearchAndFilteringMenu()
    {
        while (true)
        {
            Console.WriteLine("\n============ SEARCH & FILTERING ============");
            Console.WriteLine("1. Filter Sales By Customer");
            Console.WriteLine("2. Filter Sales By Product");
            Console.WriteLine("3. Filter Sales By Category");
            Console.WriteLine("4. Filter Sales By Date");
            Console.WriteLine("0. Back");
            Console.WriteLine("============================================");

            Console.Write("Select an option: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 4)
            {
                Console.WriteLine("Invalid option.");
                continue;
            }

            if (choice == 0)
                return;

            IEnumerable<SalesReport> result;

            switch (choice)
            {
                case 1:
                    Console.Write("Enter customer name: ");
                    var customerName = Console.ReadLine() ?? "";

                    result = _service.FilterSalesByCustomer(customerName);
                    break;

                case 2:
                    Console.Write("Enter product name: ");
                    var productName = Console.ReadLine() ?? "";

                    result = _service.FilterSalesByProduct(productName);
                    break;

                case 3:
                    Console.Write("Enter category name: ");
                    var categoryName = Console.ReadLine() ?? "";

                    result = _service.FilterSalesByCategory(categoryName);
                    break;

                case 4:
                    Console.Write("Enter start date (yyyy-MM-dd): ");
                    var startInput = Console.ReadLine();

                    Console.Write("Enter end date (yyyy-MM-dd): ");
                    var endInput = Console.ReadLine();

                    if (!DateOnly.TryParse(startInput, out var startDate) ||
                        !DateOnly.TryParse(endInput, out var endDate))
                    {
                        Console.WriteLine("Invalid date format.");
                        continue;
                    }

                    try
                    {
                        result = _service.FilterSalesByDate(startDate, endDate);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }

                    break;

                default:
                    continue;
            }

            DisplaySales(result);
        }
    }

    private void DisplaySales(IEnumerable<SalesReport> sales)
    {
        var result = sales.ToList();

        if (!result.Any())
        {
            Console.WriteLine("\nNo sales found.");
            return;
        }

        Console.WriteLine(
            $"\n{"Sale ID",-10} | {"Customer",-16} | {"Product",-18} | {"Quantity",-10} | {"Date",-12} | {"Revenue",-12}"
        );

        Console.WriteLine(new string('-', 100));

        foreach (var sale in result)
        {
            Console.WriteLine(
                $"{sale.SaleId,-10} | {sale.customer,-16} | {sale.Product,-18} | {sale.Quantity,-10} | {sale.Date:yyyy-MM-dd} | {sale.Revenue,-12:N2}"
            );
        }

        Console.WriteLine(new string('-', 100));
        Console.WriteLine($"Results found: {result.Count}");
    }

    // Revenue Statistics

    private void DisplayRevenueStatistics()
    {
        var statistics = _service.GetSalesStatistics();

        Console.WriteLine("\n=========== REVENUE STATISTICS ===========\n");

        Console.WriteLine($"Total Sales:          {statistics.TotalSales}");
        Console.WriteLine($"Total Quantity Sold:  {statistics.TotalQuantitySold}");
        Console.WriteLine($"Total Revenue:        {statistics.TotalRevenue:N2}");
        Console.WriteLine($"Average Order Value:  {statistics.AverageOrderValue:N2}");
        Console.WriteLine($"Highest Sale Value:   {statistics.HighestSaleValue:N2}");
        Console.WriteLine($"Lowest Sale Value:    {statistics.LowestSaleValue:N2}");

        Console.WriteLine("\n==========================================");
    }

    // Sorting

    private void SortSalesReportMenu()
    {
        Console.WriteLine("\n============= SORT SALES REPORTS =============");
        Console.WriteLine("1. Sort By Revenue (Descending)");
        Console.WriteLine("2. Sort By Quantity (Descending)");
        Console.WriteLine("3. Sort By Date (Ascending)");
        Console.WriteLine("0. Back");
        Console.Write("Select an option: ");

        if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 3)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        switch (choice)
        {
            case 1:
                DisplaySales(_service.SortSalesReportRevenueByDesc());
                break;

            case 2:
                DisplaySales(_service.SortSalesReportQuantityByDesc());
                break;

            case 3:
                DisplaySales(_service.SortSalesReportDateByAsc());
                break;

            case 0:
                return;
        }
    }

    // Pagination

    private void DisplaySalesPagination()
    {
        Console.Write("\nEnter Page Number: ");

        if (!int.TryParse(Console.ReadLine(), out var numberPage) || numberPage <= 0)
        {
            Console.WriteLine("Invalid page number.");
            return;
        }

        Console.Write("Enter Page Size: ");

        if (!int.TryParse(Console.ReadLine(), out var pageSize) || pageSize <= 0)
        {
            Console.WriteLine("Invalid page size.");
            return;
        }

        var result = _service.SalesPagination(numberPage, pageSize);

        Console.WriteLine("\n============== SALES PAGINATION ==============");
        Console.WriteLine(
            $"Page: {result.PageNumber} | Page Size: {result.PageSize} | Total Pages: {result.TOtalPages}"
        );

        if (result.results.Count == 0)
        {
            Console.WriteLine("No sales found on this page.");
            return;
        }

        Console.WriteLine("\nSale ID | Customer | Product | Revenue");
        Console.WriteLine("---------------------------------------");

        foreach (var sale in result.results)
        {
            Console.WriteLine(
                $"{sale.SaleId} | {sale.customer} | {sale.Product} | {sale.Revenue:N2}"
            );
        }

        Console.WriteLine($"\nShowing {result.results.Count} sales.");
    }

    private void WaitForUser()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
