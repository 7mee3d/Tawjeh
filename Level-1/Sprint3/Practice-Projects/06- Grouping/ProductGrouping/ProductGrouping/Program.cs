
using ProductGrouping.Models;

namespace ProductGrouping;

class Program
{
    static void Main(string[] args)
    {
        var products = new List<Product>
        {
            new(1, "Laptop", "Electronics", 1200m),
            new(2, "Mouse", "Electronics", 25m),
            new(3, "Keyboard", "Electronics", 50m),
            new(4, "Chair", "Furniture", 150m),
            new(5, "Desk", "Furniture", 300m),
            new(6, "Notebook", "Stationery", 10m),
            new(7, "Pen", "Stationery", 5m),
            new(8, "Monitor", "Electronics", 250m)
        };

        #region EX1 - Group Products By Category

        Console.WriteLine("\nEX1 - Group Products By Category");

        var productsByCategory = products.GroupBy(
            p => p.Category
        );

        foreach (var group in productsByCategory)
        {
            Console.WriteLine($"\n{group.Key}");

            foreach (var product in group)
                Console.WriteLine(product.Name);
        }

        #endregion

        #region EX2 - Count Products In Each Category

        Console.WriteLine("\nEX2 - Count Products In Each Category");

        var categoryCounts = products.GroupBy(
            p => p.Category
        );

        foreach (var group in categoryCounts)
            Console.WriteLine($"{group.Key} - {group.Count()}");

        #endregion

        #region EX3 - Calculate Average Price By Category

        Console.WriteLine("\nEX3 - Calculate Average Price By Category");

        var averagePrices = products.GroupBy(
            p => p.Category
        );

        foreach (var group in averagePrices)
        {
            var averagePrice = group.Average(p => p.Price);

            Console.WriteLine($"{group.Key} - {averagePrice}");
        }

        #endregion

        #region EX4 - Find Most Expensive Product In Each Category

        Console.WriteLine("\nEX4 - Find Most Expensive Product In Each Category");

        var expensiveProducts = products.GroupBy(
            p => p.Category
        );

        foreach (var group in expensiveProducts)
        {
            var expensiveProduct = group.MaxBy(p => p.Price);

            Console.WriteLine($"{group.Key} - {expensiveProduct?.Name}");
        }

        #endregion

        #region EX5 - Group Products By Category And Price Range

        Console.WriteLine("\nEX5 - Group Products By Category And Price Range");

        var groupedProducts = products.GroupBy(
            p => new
            {
                p.Category,
                PriceRange = p.Price >= 100 ? "Expensive" : "Cheap"
            }
        );

        foreach (var group in groupedProducts)
        {
            Console.WriteLine($"\n{group.Key.Category} - {group.Key.PriceRange}");

            foreach (var product in group)
                Console.WriteLine(product.Name);
        }

        #endregion

        #region EX6 - Group Products Using ToLookup

        Console.WriteLine("\nEX6 - Group Products Using ToLookup");

        var productsLookup = products.ToLookup(
            p => p.Category
        );

        foreach (var group in productsLookup)
        {
            Console.WriteLine($"\n{group.Key}");

            foreach (var product in group)
                Console.WriteLine(product.Name);
        }

        #endregion
    }

  
}
