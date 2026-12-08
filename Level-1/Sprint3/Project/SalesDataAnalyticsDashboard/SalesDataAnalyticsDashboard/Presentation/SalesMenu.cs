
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
            Console.WriteLine();
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("============================================");
            Console.Write("Select an option: ");

            if (!byte.TryParse(Console.ReadLine(), out var choice) || choice > 4)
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
            }

            WaitForUser();
        }
    }

    private void ShowSalesReport()
    {
        var salesReport = _service.GetSalesReport();

        Console.WriteLine("\n================ SALES REPORT ================");

        Console.WriteLine(
            $"{"Sale ID",-10} | {"Customer",-16} | {"Product",-18} | {"Quantity",-10} | {"Date",-12} | {"Revenue",-12}"
        );

        Console.WriteLine(new string('-', 100));

        foreach (var sale in salesReport)
        {
            Console.WriteLine(
                $"{sale.SaleId,-10} | {sale.customer,-16} | {sale.Product,-18} | {sale.Quantity,-10} | {sale.Date:yyyy-MM-dd} | {sale.Revenue,-12:N2}"
            );
        }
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

    private void DisplaySaleDetails(Models.SalesReport sale)
    {
        Console.WriteLine($"Sale ID: {sale.SaleId}");
        Console.WriteLine($"Customer: {sale.customer}");
        Console.WriteLine($"Product: {sale.Product}");
        Console.WriteLine($"Quantity: {sale.Quantity}");
        Console.WriteLine($"Date: {sale.Date:yyyy-MM-dd}");
        Console.WriteLine($"Revenue: {sale.Revenue:N2}");
    }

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
                DisplaySortedSales(_service.SortSalesReportRevenueByDesc());
                break;

            case 2:
                DisplaySortedSales(_service.SortSalesReportQuantityByDesc());
                break;

            case 3:
                DisplaySortedSales(_service.SortSalesReportDateByAsc());
                break;

            case 0:
                return;
        }
    }

    private void DisplaySortedSales(IEnumerable<Models.SalesReport> sales)
    {
        Console.WriteLine("\n================ SORTED SALES ================");

        Console.WriteLine(
            $"{"Sale ID",-10} | {"Customer",-16} | {"Product",-18} | {"Quantity",-10} | {"Date",-12} | {"Revenue",-12}"
        );

        Console.WriteLine(new string('-', 100));

        foreach (var sale in sales)
        {
            Console.WriteLine(
                $"{sale.SaleId,-10} | {sale.customer,-16} | {sale.Product,-18} | {sale.Quantity,-10} | {sale.Date:yyyy-MM-dd} | {sale.Revenue,-12:N2}"
            );
        }
    }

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
