namespace SalesDataAnalyticsDashboard.Models;

public record SalesReport(
    int SaleId , string customer , string Product , int Quantity , DateOnly Date ,     decimal Revenue

);
