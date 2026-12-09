
namespace SalesAggregation;

class Program
{
    static void Main(string[] args)
    {
        var sales = new List<Sale>
        {
            new(1, "Ahmed", "Laptop", 1200m, 2),
            new(2, "Omar", "Mouse", 25m, 5),
            new(3, "Sara", "Keyboard", 50m, 3),
            new(4, "Ahmed", "Monitor", 300m, 1),
            new(5, "Omar", "Chair", 150m, 2),
            new(6, "Sara", "Headphones", 80m, 4),
            new(7, "Ali", "Desk", 250m, 1)
        };

        #region EX1 - Calculate Total Revenue

        Console.WriteLine("\nEX1 - Calculate Total Revenue");

        var totalRevenue = sales.Sum(s => s.Price * s.Quantity);

        Console.WriteLine($"Total Revenue: {totalRevenue}");

        #endregion

        #region EX2 - Count Total Sales

        Console.WriteLine("\nEX2 - Count Total Sales");

        var totalSales = sales.Count();

        Console.WriteLine($"Total Sales: {totalSales}");

        #endregion

        #region EX3 - Calculate Average Sale Price

        Console.WriteLine("\nEX3 - Calculate Average Sale Price");

        var averagePrice = sales.Average(s => s.Price);

        Console.WriteLine($"Average Price: {averagePrice}");

        #endregion

        #region EX4 - Find Minimum And Maximum Price

        Console.WriteLine("\nEX4 - Find Minimum And Maximum Price");

        var minimumPrice = sales.Min(s => s.Price);
        var maximumPrice = sales.Max(s => s.Price);

        Console.WriteLine($"Minimum Price: {minimumPrice}");
        Console.WriteLine($"Maximum Price: {maximumPrice}");

        #endregion

        #region EX5 - Find Most Expensive And Cheapest Sale

        Console.WriteLine("\nEX5 - Find Most Expensive And Cheapest Sale");

        var mostExpensiveSale = sales.MaxBy(s => s.Price);
        var cheapestSale = sales.MinBy(s => s.Price);

        Console.WriteLine($"Most Expensive: {mostExpensiveSale?.ProductName}");
        Console.WriteLine($"Cheapest: {cheapestSale?.ProductName}");

        #endregion

        #region EX6 - Calculate Total Quantity Using Aggregate

        Console.WriteLine("\nEX6 - Calculate Total Quantity Using Aggregate");

        var totalQuantity = sales.Aggregate(
            0,
            (total, sale) => total + sale.Quantity
        );

        Console.WriteLine($"Total Quantity: {totalQuantity}");

        #endregion

        #region EX7 - Calculate Total Revenue For Each Customer

        Console.WriteLine("\nEX7 - Calculate Total Revenue For Each Customer");

        var customerRevenue = sales
            .GroupBy(s => s.CustomerName)
            .Select(group => new
            {
                CustomerName = group.Key,
                TotalRevenue = group.Sum(s => s.Price * s.Quantity)
            });

        foreach (var customer in customerRevenue)
        {
            Console.WriteLine(
                $"{customer.CustomerName} - {customer.TotalRevenue}"
            );
        }

        #endregion
    }

    public record Sale(
        int Id,
        string CustomerName,
        string ProductName,
        decimal Price,
        int Quantity
    );
}
