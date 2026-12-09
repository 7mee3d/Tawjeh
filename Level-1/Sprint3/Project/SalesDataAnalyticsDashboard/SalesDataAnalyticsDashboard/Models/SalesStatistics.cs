namespace SalesDataAnalyticsDashboard.Models;

public record SalesStatistics(
    int TotalSales,
    int TotalQuantitySold,
    decimal TotalRevenue,
    decimal AverageOrderValue,
    decimal HighestSaleValue,
    decimal LowestSaleValue
);