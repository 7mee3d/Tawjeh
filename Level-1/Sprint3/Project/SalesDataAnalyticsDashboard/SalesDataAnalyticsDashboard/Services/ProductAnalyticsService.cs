
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public class ProductAnalyticsService
{
    List<Product> products = new();
    List<Sale> sales = new();

    public ProductAnalyticsService()
    {
        products = SeedData.Products;
        sales = SeedData.Sales;
    }

    public IEnumerable<ProductSales> GetTopSellingProducts()
    {
        var result = products
            .GroupJoin(
                sales,
                product => product.Id,
                sale => sale.ProductId,
                (product, productSales) => new ProductSales(
                    product.Name,
                    productSales.Sum(sale => sale.Quantity)
                )
            )
            .OrderByDescending(product => product.QuantitySold);

        return result;
    }
}
