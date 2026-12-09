
namespace SalesJoining;

class Program
{
    static void Main(string[] args)
    {
        var customers = new List<Customer>
        {
            new(1, "Ahmed"),
            new(2, "Omar"),
            new(3, "Sara"),
            new(4, "Mona"),
            new(5, "Ali")
        };

        var products = new List<Product>
        {
            new(1, "Laptop", 1200m),
            new(2, "Mouse", 25m),
            new(3, "Keyboard", 50m),
            new(4, "Chair", 150m)
        };

        var sales = new List<Sale>
        {
            new(1, 1, 1, 1),
            new(2, 1, 2, 2),
            new(3, 2, 3, 1),
            new(4, 3, 4, 2)
        };

        #region EX1 - Join Sales With Customers

        Console.WriteLine("\nEX1 - Join Sales With Customers");

        var salesWithCustomers = sales.Join(
            customers,
            sale => sale.CustomerId,
            customer => customer.Id,
            (sale, customer) => new
            {
                SaleId = sale.Id,
                CustomerName = customer.Name
            }
        );

        foreach (var item in salesWithCustomers)
            Console.WriteLine($"{item.SaleId} - {item.CustomerName}");

        #endregion

        #region EX2 - Join Sales With Products

        Console.WriteLine("\nEX2 - Join Sales With Products");

        var salesWithProducts = sales.Join(
            products,
            sale => sale.ProductId,
            product => product.Id,
            (sale, product) => new
            {
                SaleId = sale.Id,
                ProductName = product.Name,
                product.Price
            }
        );

        foreach (var item in salesWithProducts)
            Console.WriteLine($"{item.SaleId} - {item.ProductName} - {item.Price}");

        #endregion

        #region EX3 - Join Customers With Their Sales

        Console.WriteLine("\nEX3 - Join Customers With Their Sales");

        var customersWithSales = customers.GroupJoin(
            sales,
            customer => customer.Id,
            sale => sale.CustomerId,
            (customer, customerSales) => new
            {
                CustomerName = customer.Name,
                Sales = customerSales
            }
        );

        foreach (var item in customersWithSales)
        {
            Console.WriteLine($"\n{item.CustomerName}");

            foreach (var sale in item.Sales)
                Console.WriteLine($"Sale ID: {sale.Id}");
        }

        #endregion

        #region EX4 - Left Outer Join

        Console.WriteLine("\nEX4 - Left Outer Join");

        var allCustomers = customers
            .GroupJoin(
                sales,
                customer => customer.Id,
                sale => sale.CustomerId,
                (customer, customerSales) => new
                {
                    Customer = customer,
                    Sales = customerSales
                }
            )
            .SelectMany(
                item => item.Sales.DefaultIfEmpty(),
                (item, sale) => new
                {
                    CustomerName = item.Customer.Name,
                    SaleId = sale == null ? "No Sales" : sale.Id.ToString()
                }
            );

        foreach (var item in allCustomers)
            Console.WriteLine($"{item.CustomerName} - {item.SaleId}");

        #endregion

        #region EX5 - Customers Without Sales

        Console.WriteLine("\nEX5 - Customers Without Sales");

        var customersWithoutSales = customers
            .GroupJoin(
                sales,
                customer => customer.Id,
                sale => sale.CustomerId,
                (customer, customerSales) => new
                {
                    Customer = customer,
                    Sales = customerSales
                }
            )
            .Where(item => !item.Sales.Any());

        foreach (var item in customersWithoutSales)
            Console.WriteLine(item.Customer.Name);

        #endregion
    }

    public record Customer(int Id, string Name);

    public record Product(int Id, string Name, decimal Price);

    public record Sale(int Id, int CustomerId, int ProductId, int Quantity);
}
