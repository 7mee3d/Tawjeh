
namespace ProductSetOperations;

class Program
{
    static void Main(string[] args)
    {
        var products = new List<Product>
        {
            new(1, "Laptop", "Electronics"),
            new(2, "Mouse", "Electronics"),
            new(3, "Chair", "Furniture"),
            new(4, "Desk", "Furniture"),
            new(5, "Keyboard", "Electronics"),
            new(6, "Notebook", "Stationery")
        };

        var secondProducts = new List<Product>
        {
            new(7, "Monitor", "Electronics"),
            new(8, "Table", "Furniture"),
            new(9, "Pen", "Stationery")
        };

        var firstCategories = new List<string>
        {
            "Electronics",
            "Furniture",
            "Stationery",
            "Electronics"
        };

        var secondCategories = new List<string>
        {
            "Electronics",
            "Furniture",
            "Clothing"
        };

        #region EX1 - Get Distinct Categories

        Console.WriteLine("\nEX1 - Get Distinct Categories");

        var distinctCategories = firstCategories.Distinct();

        foreach (var category in distinctCategories)
            Console.WriteLine(category);

        #endregion

        #region EX2 - Get Distinct Products By Category

        Console.WriteLine("\nEX2 - Get Distinct Products By Category");

        var distinctProducts = products.DistinctBy(
            p => p.Category
        );

        foreach (var product in distinctProducts)
            Console.WriteLine($"{product.Name} - {product.Category}");

        #endregion

        #region EX3 - Combine Categories Using Union

        Console.WriteLine("\nEX3 - Combine Categories Using Union");

        var allCategories = firstCategories.Union(secondCategories);

        foreach (var category in allCategories)
            Console.WriteLine(category);

        #endregion

        #region EX4 - Get Common Categories Using Intersect

        Console.WriteLine("\nEX4 - Get Common Categories Using Intersect");

        var commonCategories = firstCategories.Intersect(secondCategories);

        foreach (var category in commonCategories)
            Console.WriteLine(category);

        #endregion

        #region EX5 - Get Different Categories Using Except

        Console.WriteLine("\nEX5 - Get Different Categories Using Except");

        var differentCategories = firstCategories.Except(secondCategories);

        foreach (var category in differentCategories)
            Console.WriteLine(category);

        #endregion

        #region EX6 - Combine Products Using Concat

        Console.WriteLine("\nEX6 - Combine Products Using Concat");

        var allProducts = products.Concat(secondProducts);

        foreach (var product in allProducts)
            Console.WriteLine(product.Name);

        #endregion

        #region EX7 - Check Categories Using Contains

        Console.WriteLine("\nEX7 - Check Categories Using Contains");

        var hasElectronics = firstCategories.Contains("Electronics");
        var hasClothing = firstCategories.Contains("Clothing");

        Console.WriteLine($"Electronics: {hasElectronics}");
        Console.WriteLine($"Clothing: {hasClothing}");

        #endregion
    }

    public record Product(int Id, string Name, string Category);
}
