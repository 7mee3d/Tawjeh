using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Data;


public static class SeedData
{
    public static List<Customer> Customers => new()
    {
        new(1, "Ahmed Ali", "ahmed@example.com"),
        new(2, "Mohamed Hassan", "mohamed@example.com"),
        new(3, "Sara Adel", "sara@example.com"),
        new(4, "Omar Khaled", "omar@example.com"),
        new(5, "Nour Samir", "nour@example.com"),
        new(6, "Mariam Ashraf", "mariam@example.com"),
        new(7, "Youssef Amr", "youssef@example.com"),
        new(8, "Salma Hany", "salma@example.com"),
        new(9, "Ali Mahmoud", "ali@example.com"),
        new(10, "Hana Mostafa", "hana@example.com")
    };

    public static List<Category> Categories => new()
    {
        new(1, "Electronics"),
        new(2, "Accessories"),
        new(3, "Furniture"),
        new(4, "Clothing"),
        new(5, "Books"),
        new(6, "Sports"),
        new(7, "Gaming"),
        new(8, "Kitchen"),
        new(9, "Home Appliances"),
        new(10, "Office Supplies")
    };

    public static List<Product> Products => new()
    {
        new(1, "Laptop", 1, 25000m),
        new(2, "Smartphone", 1, 15000m),
        new(3, "Mouse", 2, 500m),
        new(4, "Keyboard", 2, 1200m),
        new(5, "Office Chair", 3, 3500m),
        new(6, "T-Shirt", 4, 400m),
        new(7, "Programming Book", 5, 800m),
        new(8, "Football", 6, 600m),
        new(9, "Gaming Headset", 7, 2200m),
        new(10, "Coffee Maker", 8, 1800m)
    };

    public static List<Sale> Sales => new()
    {
        new(1, 1, 1, 2, new DateTime(2026, 1, 5)),
        new(2, 2, 3, 3, new DateTime(2026, 1, 8)),
        new(3, 3, 2, 1, new DateTime(2026, 1, 12)),
        new(4, 1, 4, 2, new DateTime(2026, 2, 3)),
        new(5, 4, 5, 1, new DateTime(2026, 2, 10)),
        new(6, 5, 6, 4, new DateTime(2026, 2, 15)),
        new(7, 6, 7, 2, new DateTime(2026, 3, 1)),
        new(8, 2, 8, 3, new DateTime(2026, 3, 7)),
        new(9, 7, 9, 1, new DateTime(2026, 3, 12)),
        new(10, 3, 10, 2, new DateTime(2026, 3, 20))
    };
}
