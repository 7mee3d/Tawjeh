
using ElementConversionPractice.Models;

namespace ElementConversionPractice;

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
            new(6, "Headphones", "Electronics", 80m),
            new(7, "Monitor", "Electronics", 250m),
            new(8, "Notebook", "Stationery", 10m)
        };

        #region EX1 — First Product

        Console.WriteLine("\nEX1 - First Product");

        var firstProduct = products.First();

        Console.WriteLine(firstProduct);

        #endregion

        #region EX2 — FirstOrDefault

        Console.WriteLine("\nEX2 - FirstOrDefault");

        var product = products.FirstOrDefault(
            p => p.Price > 2000
        );

        Console.WriteLine(product);

        #endregion

        #region EX3 — Single Product

        Console.WriteLine("\nEX3 - Single Product");

        var singleProduct = products.Single(
            p => p.Id == 3
        );

        Console.WriteLine(singleProduct);

        #endregion

        #region EX4 — SingleOrDefault

        Console.WriteLine("\nEX4 - SingleOrDefault");

        var missingProduct = products.SingleOrDefault(
            p => p.Id == 20
        );

        Console.WriteLine(missingProduct);

        #endregion

        #region EX5 — DefaultIfEmpty

        Console.WriteLine("\nEX5 — DefaultIfEmpty");

        var expensiveProducts = products.Where(
            p => p.Price > 2000
        ).DefaultIfEmpty();

        foreach (var item in expensiveProducts)
            Console.WriteLine(item);

        #endregion

        #region EX6 — Convert To List And Array

        Console.WriteLine("\nEX6 - Convert To List And Array");

        var cheapProductsList = products.Where(
            p => p.Price < 100
        ).ToList();

        foreach (var item in cheapProductsList)
            Console.WriteLine(item);

        var productsArray = products.ToArray();

        Console.WriteLine("\nProducts Array:");

        foreach (var item in productsArray)
            Console.WriteLine(item);

        #endregion

        #region EX7 — Convert To Dictionary

        Console.WriteLine("\nEX7 - Convert To Dictionary");

        var productsDictionary = products.ToDictionary(
            p => p.Id,
            p => p.Name
        );

        foreach (var item in productsDictionary)
            Console.WriteLine($"{item.Key} - {item.Value}");

        #endregion

        #region EX8 — HashSet And Lookup

        Console.WriteLine("\nEX8 - HashSet And Lookup");

        var categories = products.Select(
            p => p.Category
        ).ToHashSet();

        Console.WriteLine("\nCategories:");

        foreach (var category in categories)
            Console.WriteLine(category);

        var productsLookup = products.ToLookup(
            p => p.Category
        );

        Console.WriteLine("\nProducts By Category:");

        foreach (var category in productsLookup)
        {
            Console.WriteLine($"\n{category.Key}");

            foreach (var item in category)
                Console.WriteLine(item.Name);
        }

        #endregion
    }
}
