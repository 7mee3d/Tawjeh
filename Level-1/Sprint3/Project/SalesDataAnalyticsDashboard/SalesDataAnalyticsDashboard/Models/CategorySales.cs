
namespace SalesDataAnalyticsDashboard.Models;

public record CategorySales(
    string CategoryName,
    int SalesCount,
    int QuantitySold,
    decimal TotalRevenue
);
