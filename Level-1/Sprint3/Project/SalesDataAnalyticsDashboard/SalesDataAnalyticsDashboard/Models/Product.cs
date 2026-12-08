namespace SalesDataAnalyticsDashboard.Models;

public record Product(
    int Id,
    string Name,
    int CategoryId,
    decimal Price
);