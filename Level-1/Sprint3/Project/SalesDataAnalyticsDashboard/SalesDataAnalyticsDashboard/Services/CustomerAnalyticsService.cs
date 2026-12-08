
using SalesDataAnalyticsDashboard.Data;
using SalesDataAnalyticsDashboard.Models;

namespace SalesDataAnalyticsDashboard.Services;

public class CustomerAnalyticsService
{
    List<Customer> customers = new();
    List<Sale> sales = new();
    List<Product> products = new();

    public CustomerAnalyticsService()
    {
        customers = SeedData.Customers;
        sales = SeedData.Sales;
        products = SeedData.Products;
    }

    public IEnumerable<CustomerRevenue> GetRevenuePerCustomer()
    {
        var result = customers
            .Join(
                sales,
                customer => customer.Id,
                sale => sale.CustomerId,
                (customer, sale) => new
                {
                    Customer = customer,
                    Sale = sale
                }
            )
            .Join(
                products,
                item => item.Sale.ProductId,
                product => product.Id,
                (item, product) => new
                {
                    item.Customer.Name,
                    Revenue = item.Sale.Quantity * product.Price
                }
            )
            .GroupBy(item => item.Name)
            .Select(group => new CustomerRevenue(
                group.Key,
                group.Sum(item => item.Revenue)
            ))
            .OrderByDescending(customer => customer.TotalRevenue);

        return result;
    }

    public IEnumerable<Customer> GetCustomersWithoutPurchases()
    {
        var result = customers
            .Where(customer => !sales.Any(
                sale => sale.CustomerId == customer.Id
            ));

        return result;
    }
}
