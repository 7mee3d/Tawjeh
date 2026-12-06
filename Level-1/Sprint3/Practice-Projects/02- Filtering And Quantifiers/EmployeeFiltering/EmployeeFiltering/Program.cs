using EmployeeFiltering.Models;

namespace EmployeeFiltering;

class Program
{
    static void Main(string[] args)
    {
        var employees = new List<Employee>
{
    new(1, "Ahmed", "IT", 15000, true),
    new(2, "Mona", "HR", 9000, true),
    new(3, "Omar", "IT", 18000, false),
    new(4, "Sara", "Finance", 12000, true),
    new(5, "Youssef", "Marketing", 8000, false),
    new(6, "Nada", "HR", 14000, true),
    new(7, "Khaled", "IT", 11000, true),
    new(8, "Salma", "Finance", 20000, true),
    new(9, "Hassan", "Marketing", 10000, false),
    new(10, "Farah", "IT", 16000, true)
};

        var mixedItems = new List<object>
{
    new Employee(11, "Ramy", "IT", 13000, true),
    "Hello World",
    150,
    new Employee(12, "Tariq", "HR", 11000, true),
    true,
    250.5,
    new Employee(13, "Laila", "Finance", 17000, false)
};



        #region EX 1 - Basic Filtering with Where

        Console.WriteLine("\n\nEX 1 — Basic Filtering with Where");

        var resultE1 = employees.Where(e => e.Salary > 12_000);

        foreach (var item in resultE1)
            Console.WriteLine(item);

        #endregion

        #region EX 2 - Multiple Conditions with Where

        Console.WriteLine("\n\nEX 2 — Multiple Conditions with Where");

        //way 1 
        //var resultE2 = employees.Where(e => e.Department == "IT" && e.Salary > 12_000 && e.IsActive).ToList();

        //way 2 

        var resultE2 =
            employees.Where(e => e.Department == "IT")
            .Where(e => e.Salary > 12_000)
            .Where(e => e.IsActive).ToList();

        foreach (var item in resultE2)
            Console.WriteLine(item);


        #endregion

        #region EX 3 — Filtering by Runtime Type
        Console.WriteLine("\n\nEX 3 — Filtering by Runtime Type");

        var resultE3 = mixedItems.OfType<Employee>();

        foreach (var employee in resultE3)
        {
            Console.WriteLine(employee);
        }
        #endregion

        #region EX 4 — Checking Existence with Any

        Console.WriteLine("\n\nEX 4 — Checking Existence with Any");

        var resultE4 = employees.Any(e => e.Department == "Finance" && e.Salary > 15_000);

        Console.WriteLine(resultE4);

        //why use the any -> because i need one of most one row correct the consdition 
        #endregion

        #region EX 5 — Validating All Elements with All

        Console.WriteLine("\n\nEX 5 — Validating All Elements with All");

        var resultE5 = employees.All(e => e.IsActive);
        Console.WriteLine(resultE5);

        #endregion

        #region EX 6 — Checking Values with Contains

        Console.WriteLine("\n\nEX 6 — Checking Values with Contains");
        List<string> department = ["IT", "HR", "Finance"];

        var resultE6 = department.Contains("Marketing");
        Console.WriteLine(resultE6);

        #endregion
    }
}
