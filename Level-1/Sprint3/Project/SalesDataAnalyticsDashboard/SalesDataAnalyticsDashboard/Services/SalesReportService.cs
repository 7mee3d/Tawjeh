
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public class SalesReportService
{
    private readonly List<Sale> _sales;
    private readonly List<Customer> _customers;
    private readonly List<Product> _products;
    private readonly List<Category> _categories;

    public SalesReportService()
    {
        _sales = SeedData.Sales;
        _customers = SeedData.Customers;
        _products = SeedData.Products;
        _categories = SeedData.Categories;
    }

    public IEnumerable<SalesReport> GetSalesReport()
    {
        var result = _sales
            .Join(
                _customers,
                sale => sale.CustomerId,
                customer => customer.Id,
                (sale, customer) => new
                {
                    Sale = sale,
                    Customer = customer
                })
            .Join(
                _products,
                item => item.Sale.ProductId,
                product => product.Id,
                (item, product) => new SalesReport(
                    item.Sale.Id,
                    item.Customer.Name,
                    product.Name,
                    item.Sale.Quantity,
                    DateOnly.FromDateTime(item.Sale.SaleDate),
                    item.Sale.Quantity * product.Price
                ));

        return result;
    }

    public SalesReport? GetHighestValueSale()
    {
        return GetSalesReport()
            .MaxBy(sale => sale.Revenue);
    }

    public SalesReport? GetLowestValueSale()
    {
        return GetSalesReport()
            .MinBy(sale => sale.Revenue);
    }

    public IEnumerable<SalesReport> SortSalesReportRevenueByDesc()
    {
        return GetSalesReport()
            .OrderByDescending(sale => sale.Revenue);
    }

    public IEnumerable<SalesReport> SortSalesReportQuantityByDesc()
    {
        return GetSalesReport()
            .OrderByDescending(sale => sale.Quantity);
    }

    public IEnumerable<SalesReport> SortSalesReportDateByAsc()
    {
        return GetSalesReport()
            .OrderBy(sale => sale.Date);
    }

    // Search & Filtering

    public IEnumerable<SalesReport> FilterSalesByCustomer(string customerName)
    {
        return GetSalesReport()
            .Where(sale => sale.customer.Contains(
                customerName,
                StringComparison.OrdinalIgnoreCase
            ));
    }

    public IEnumerable<SalesReport> FilterSalesByProduct(string productName)
    {
        return GetSalesReport()
            .Where(sale => sale.Product.Contains(
                productName,
                StringComparison.OrdinalIgnoreCase
            ));
    }

    public IEnumerable<SalesReport> FilterSalesByCategory(string categoryName)
    {
        var productIds = _products
            .Join(
                _categories,
                product => product.CategoryId,
                category => category.Id,
                (product, category) => new
                {
                    ProductId = product.Id,
                    CategoryName = category.Name
                })
            .Where(item => item.CategoryName.Contains(
                categoryName,
                StringComparison.OrdinalIgnoreCase
            ))
            .Select(item => item.ProductId)
            .ToHashSet();

        return GetSalesReport()
            .Where(sale => productIds.Contains(
                _sales.First(item => item.Id == sale.SaleId).ProductId
            ));
    }

    public IEnumerable<SalesReport> FilterSalesByDate(
        DateOnly startDate,
        DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "Start date cannot be greater than end date."
            );
        }

        return GetSalesReport()
            .Where(sale => sale.Date >= startDate && sale.Date <= endDate);
    }

    // Revenue Statistics

    public decimal GetTotalRevenue()
    {
        return GetSalesReport()
            .Sum(sale => sale.Revenue);
    }

    public decimal GetAverageOrderValue()
    {
        var sales = GetSalesReport().ToList();

        if (!sales.Any())
            return 0;

        return sales.Average(sale => sale.Revenue);
    }

    public SalesStatistics GetSalesStatistics()
    {
        var sales = GetSalesReport().ToList();

        if (!sales.Any())
        {
            return new SalesStatistics(0, 0, 0, 0, 0, 0);
        }

        return new SalesStatistics(
            sales.Count,
            sales.Sum(sale => sale.Quantity),
            sales.Sum(sale => sale.Revenue),
            sales.Average(sale => sale.Revenue),
            sales.Max(sale => sale.Revenue),
            sales.Min(sale => sale.Revenue)
        );
    }

    // Pagination

    public PagedResult<SalesReport> SalesPagination(
        int numberPage,
        int pageSize)
    {
        if (numberPage <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(numberPage),
                "Page number must be greater than zero."
            );
        }

        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                "Page size must be greater than zero."
            );
        }

        var salesReport = GetSalesReport()
            .OrderBy(sale => sale.SaleId)
            .ToList();

        var totalCount = salesReport.Count;

        var totalPages = (int)Math.Ceiling(
            (double)totalCount / pageSize
        );

        var results = salesReport
            .Skip((numberPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<SalesReport>(
            results,
            numberPage,
            pageSize,
            totalPages
        );
    }
}
