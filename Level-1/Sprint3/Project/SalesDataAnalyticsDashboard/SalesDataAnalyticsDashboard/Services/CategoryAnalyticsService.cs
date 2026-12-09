
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public class CategoryAnalyticsService
{
    List<Category> categories = new();
    List<Product> products = new();
    List<Sale> sales = new();

    public CategoryAnalyticsService()
    {
        categories = SeedData.Categories;
        products = SeedData.Products;
        sales = SeedData.Sales;
    }

    public IEnumerable<CategorySales> GetSalesByCategory()
    {
        var result = categories
            .Join(
                products,
                category => category.Id,
                product => product.CategoryId,
                (category, product) => new
                {
                    Category = category,
                    Product = product
                }
            )
            .SelectMany(
                item => sales.Where(
                    sale => sale.ProductId == item.Product.Id
                ),
                (item, sale) => new
                {
                    CategoryName = item.Category.Name,
                    Sale = sale,
                    Revenue = sale.Quantity * item.Product.Price
                }
            )
            .GroupBy(item => item.CategoryName)
            .Select(group => new CategorySales(
                group.Key,
                group.Count(),
                group.Sum(item => item.Sale.Quantity),
                group.Sum(item => item.Revenue)
            ))
            .OrderByDescending(category => category.TotalRevenue);

        return result;
    }
}
