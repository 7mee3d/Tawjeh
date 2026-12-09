
using System.Linq.Expressions;

namespace CustomProductQueries;

class Program
{
    static void Main(string[] args)
    {
        var products = new List<Product>
        {
            new(1, "Laptop", 1200m),
            new(2, "Mouse", 25m),
            new(3, "Keyboard", 50m),
            new(4, "Monitor", 300m),
            new(5, "Chair", 150m)
        };

        #region EX1 - Use Custom Where

        Console.WriteLine("\nEX1 - Use Custom Where");

        var expensiveProducts = products.WhereCustom(
            p => p.Price > 100
        );

        foreach (var product in expensiveProducts)
            Console.WriteLine(product.Name);

        #endregion

        #region EX2 - Use Custom Select

        Console.WriteLine("\nEX2 - Use Custom Select");

        var productNames = products.SelectCustom(
            p => p.Name
        );

        foreach (var name in productNames)
            Console.WriteLine(name);

        #endregion

        #region EX3 - Filter Products Using Custom Where

        Console.WriteLine("\nEX3 - Filter Products Using Custom Where");

        var cheapProducts = products.WhereCustom(
            p => p.Price < 100
        );

        foreach (var product in cheapProducts)
            Console.WriteLine($"{product.Name} - {product.Price}");

        #endregion

        #region EX4 - Project Products Using Custom Select

        Console.WriteLine("\nEX4 - Project Products Using Custom Select");

        var productReports = products.SelectCustom(
            p => $"{p.Name} - {p.Price}"
        );

        foreach (var report in productReports)
            Console.WriteLine(report);

        #endregion

        #region EX5 - Test Deferred Execution

        Console.WriteLine("\nEX5 - Test Deferred Execution");

        var filteredProducts = products.WhereCustom(
            p => p.Price > 100
        );

        products.Add(new Product(6, "Desk", 250m));

        foreach (var product in filteredProducts)
            Console.WriteLine(product.Name);

        #endregion

        #region EX6 - Use Expression And Func

        Console.WriteLine("\nEX6 - Use Expression And Func");

        Expression<Func<Product, bool>> expression =
            p => p.Price > 100;

        Func<Product, bool> predicate = expression.Compile();

        var result = products.Where(predicate);

        foreach (var product in result)
            Console.WriteLine(product.Name);

        #endregion
    }

    public record Product(int Id, string Name, decimal Price);
}

public static class EnumerableExtensions
{
    public static IEnumerable<T> WhereCustom<T>(
        this IEnumerable<T> source,
        Func<T, bool> predicate)
    {
        foreach (var item in source)
        {
            if (predicate(item))
                yield return item;
        }
    }

    public static IEnumerable<TResult> SelectCustom<T, TResult>(
        this IEnumerable<T> source,
        Func<T, TResult> selector)
    {
        foreach (var item in source)
            yield return selector(item);
    }
}
