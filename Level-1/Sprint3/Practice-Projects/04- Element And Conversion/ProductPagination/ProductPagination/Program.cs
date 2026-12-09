
using ProductPagination.Models;

namespace PagingPractice;

class Program
{
    static void Main(string[] args)
    {
        var products = new List<Product>
        {
            new(1, "Laptop", "Electronics", 1200m),
            new(2, "Mouse", "Electronics", 25m),
            new(3, "Keyboard", "Electronics", 50m),
            new(4, "Monitor", "Electronics", 300m),
            new(5, "Headphones", "Electronics", 80m),
            new(6, "Desk", "Furniture", 250m),
            new(7, "Chair", "Furniture", 150m),
            new(8, "Notebook", "Stationery", 10m)
        };

        #region EX1 - First Page

        Console.WriteLine("\nEX1 - First Page");

        var firstPage = products.Take(3);

        foreach (var product in firstPage)
            Console.WriteLine(product.Name);

        #endregion

        #region EX2 - Second Page

        Console.WriteLine("\nEX2 - Second Page");

        var secondPage = products.Skip(3).Take(3);

        foreach (var product in secondPage)
            Console.WriteLine(product.Name);

        #endregion

        #region EX3 - Last Page

        Console.WriteLine("\nEX3 - Last Page");

        var lastPage = products.Skip(6).Take(3);

        foreach (var product in lastPage)
            Console.WriteLine(product.Name);

        #endregion

        #region EX4 - Products Ordered By Price

        Console.WriteLine("\nEX4 - Products Ordered By Price");

        var orderedProducts = products
            .OrderBy(p => p.Price)
            .Take(3);

        foreach (var product in orderedProducts)
            Console.WriteLine($"{product.Name} - {product.Price}");

        #endregion

        #region EX5 - SkipWhile

        Console.WriteLine("\nEX5 - SkipWhile");

        var skippedProducts = products
            .OrderBy(p => p.Price)
            .SkipWhile(p => p.Price < 100);

        foreach (var product in skippedProducts)
            Console.WriteLine($"{product.Name} - {product.Price}");

        #endregion

        #region EX6 - TakeWhile

        Console.WriteLine("\nEX6 - TakeWhile");

        var takenProducts = products
            .OrderBy(p => p.Price)
            .TakeWhile(p => p.Price < 300);

        foreach (var product in takenProducts)
            Console.WriteLine($"{product.Name} - {product.Price}");

        #endregion

        #region EX7 - Dynamic Pagination

        Console.WriteLine("\nEX7 - Dynamic Pagination");

        var pageNumber = 2;
        var pageSize = 3;

        var page = products
            .OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        foreach (var product in page)
            Console.WriteLine($"{product.Id} - {product.Name}");

        #endregion
    }

}
