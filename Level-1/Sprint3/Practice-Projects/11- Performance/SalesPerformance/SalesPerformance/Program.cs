
namespace SalesPerformance;

class Program
{
    static void Main(string[] args)
    {
        var sales = new List<Sale>
        {
            new(1, "Ahmed", 1200m),
            new(2, "Omar", 25m),
            new(3, "Sara", 500m),
            new(4, "Ahmed", 300m),
            new(5, "Omar", 150m),
            new(6, "Sara", 80m),
            new(7, "Ali", 900m),
            new(8, "Ahmed", 250m)
        };

        #region EX1 - Use Any Instead Of Count

        Console.WriteLine("\nEX1 - Use Any Instead Of Count");

        var hasExpensiveSales = sales.Any(s => s.Amount > 1000);

        Console.WriteLine($"Has Expensive Sales: {hasExpensiveSales}");

        #endregion

        #region EX2 - Compare Any And Count

        Console.WriteLine("\nEX2 - Compare Any And Count");

        var hasSalesUsingAny = sales.Any();
        var hasSalesUsingCount = sales.Count() > 0;

        Console.WriteLine($"Using Any: {hasSalesUsingAny}");
        Console.WriteLine($"Using Count: {hasSalesUsingCount}");

        #endregion

        #region EX3 - Avoid Multiple Enumeration

        Console.WriteLine("\nEX3 - Avoid Multiple Enumeration");

        var expensiveSales = sales.Where(s => s.Amount > 200);

        var salesCount = expensiveSales.Count();
        var totalAmount = expensiveSales.Sum(s => s.Amount);

        Console.WriteLine($"Sales Count: {salesCount}");
        Console.WriteLine($"Total Amount: {totalAmount}");

        #endregion

        #region EX4 - Use ToList To Store Results

        Console.WriteLine("\nEX4 - Use ToList To Store Results");

        var salesList = sales
            .Where(s => s.Amount > 200)
            .ToList();

        Console.WriteLine($"Sales Count: {salesList.Count}");

        foreach (var sale in salesList)
            Console.WriteLine($"{sale.CustomerName} - {sale.Amount}");

        #endregion

        #region EX5 - Compare Deferred Execution And ToList

        Console.WriteLine("\nEX5 - Compare Deferred Execution And ToList");

        var deferredSales = sales.Where(s => s.Amount > 200);

        var storedSales = sales
            .Where(s => s.Amount > 200)
            .ToList();

        sales.Add(new Sale(9, "Mona", 700m));

        Console.WriteLine($"Deferred Count: {deferredSales.Count()}");
        Console.WriteLine($"Stored Count: {storedSales.Count}");

        #endregion

        #region EX6 - Apply Filtering Before Ordering

        Console.WriteLine("\nEX6 - Apply Filtering Before Ordering");

        var filteredSales = sales
            .Where(s => s.Amount > 100)
            .OrderByDescending(s => s.Amount);

        foreach (var sale in filteredSales)
            Console.WriteLine($"{sale.CustomerName} - {sale.Amount}");

        #endregion

        #region EX7 - Apply Ordering Before Paging

        Console.WriteLine("\nEX7 - Apply Ordering Before Paging");

        var firstThreeSales = sales
            .OrderByDescending(s => s.Amount)
            .Take(3);

        foreach (var sale in firstThreeSales)
            Console.WriteLine($"{sale.CustomerName} - {sale.Amount}");

        #endregion

        #region EX8 - Compare LINQ And Foreach

        Console.WriteLine("\nEX8 - Compare LINQ And Foreach");

        var totalUsingLinq = sales
            .Where(s => s.Amount > 100)
            .Sum(s => s.Amount);

        var totalUsingForeach = 0m;

        foreach (var sale in sales)
        {
            if (sale.Amount > 100)
                totalUsingForeach += sale.Amount;
        }

        Console.WriteLine($"LINQ Total: {totalUsingLinq}");
        Console.WriteLine($"Foreach Total: {totalUsingForeach}");

        #endregion
    }

    public record Sale(int Id, string CustomerName, decimal Amount);
}
