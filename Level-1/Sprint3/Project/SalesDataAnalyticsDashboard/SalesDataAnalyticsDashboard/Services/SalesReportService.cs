
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public class SalesReportService
{
    private readonly List<Sale> _sales;
    private readonly List<Customer> _customers;
    private readonly List<Product> _products;

    public SalesReportService()
    {
        _sales = SeedData.Sales;
        _customers = SeedData.Customers;
        _products = SeedData.Products;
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

    public PagedResult<SalesReport> SalesPagination(
        int numberPage,
        int pageSize)
    {
        if (numberPage <= 0 || pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(numberPage),
                "Page number and page size must be greater than zero."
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
