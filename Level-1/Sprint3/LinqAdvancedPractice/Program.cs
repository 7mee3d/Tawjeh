
using LinqAdvancedPractice.Extensions;
using System.Linq.Expressions;

Console.WriteLine("========== LINQ ADVANCED PRACTICE ==========");

var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

Console.WriteLine("\n1. Custom LINQ Operators");

var evenNumbers = numbers.WhereCustom(number => number % 2 == 0);
var squaredNumbers = evenNumbers.SelectCustom(number => number * number);

foreach (var number in squaredNumbers)
{
    Console.WriteLine(number);
}

Console.WriteLine("\n2. Deferred Execution");

var employees = new List<int> { 1000, 2000, 3000 };

var highSalaries = employees.WhereCustom(salary => salary >= 2000);

employees.Add(4000);

foreach (var salary in highSalaries)
{
    Console.WriteLine(salary);
}

Console.WriteLine("\n3. Func");

Func<int, bool> isEven = number => number % 2 == 0;

var funcResults = numbers.Where(isEven);

foreach (var number in funcResults)
{
    Console.WriteLine(number);
}

Console.WriteLine("\n4. Expression");

Expression<Func<int, bool>> expression = number => number % 2 == 0;

Console.WriteLine(expression);

Console.WriteLine("\n5. Performance");

var hasEvenNumbers = numbers.Any(number => number % 2 == 0);
Console.WriteLine($"Has even numbers: {hasEvenNumbers}");

var total = numbers.Where(number => number > 2).Sum();
Console.WriteLine($"Total numbers greater than 2: {total}");

Console.WriteLine("\n6. Null Validation");

try
{
    IEnumerable<int> emptySource = null!;
    emptySource.WhereCustom(number => number > 0);
}
catch (ArgumentNullException)
{
    Console.WriteLine("Source cannot be null.");
}

try
{
    numbers.WhereCustom(null!);
}
catch (ArgumentNullException)
{
    Console.WriteLine("Predicate cannot be null.");
}

try
{
    numbers.SelectCustom<int, int>(null!);
}
catch (ArgumentNullException)
{
    Console.WriteLine("Selector cannot be null.");
}

Console.WriteLine("\n7. Captured Variables");

var minimumSalary = 2000;

var salaries = new List<int> { 1500, 2500, 3000, 4000 };

var filteredSalaries = salaries.Where(salary => salary >= minimumSalary);

minimumSalary = 3000;

foreach (var salary in filteredSalaries)
{
    Console.WriteLine(salary);
}

Console.WriteLine("\n8. Deferred and Immediate Execution");

var values = new List<int> { 1, 2, 3 };

var deferred = values.Where(number => number > 1);
var immediate = values.Where(number => number > 1).ToList();

values.Add(4);

Console.WriteLine("Deferred:");

foreach (var number in deferred)
{
    Console.WriteLine(number);
}

Console.WriteLine("Immediate:");

foreach (var number in immediate)
{
    Console.WriteLine(number);
}

Console.WriteLine("\n9. Multiple Enumeration");

var result = numbers.Where(number => number > 3);

var count = result.Count();
Console.WriteLine($"Count: {count}");

var firstNumber = result.FirstOrDefault();
Console.WriteLine($"First number: {firstNumber}");

Console.WriteLine("\n10. Any vs Count");

Console.WriteLine($"Any numbers: {numbers.Any()}");
Console.WriteLine($"Numbers count: {numbers.Count()}");

Console.WriteLine("\n11. LINQ vs foreach");

var linqTotal = numbers.Where(number => number % 2 == 0).Sum();

var foreachTotal = 0;

foreach (var number in numbers)
{
    if (number % 2 == 0)
    {
        foreachTotal += number;
    }
}

Console.WriteLine($"LINQ Total: {linqTotal}");
Console.WriteLine($"Foreach Total: {foreachTotal}");

Console.WriteLine("\n========== END ==========");
