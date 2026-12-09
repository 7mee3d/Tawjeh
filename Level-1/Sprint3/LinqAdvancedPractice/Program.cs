
using LinqAdvancedPractice.Extensions;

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

System.Linq.Expressions.Expression<Func<int, bool>> expression =
    number => number % 2 == 0;

Console.WriteLine(expression);


Console.WriteLine("\n5. Performance");

var hasEvenNumbers = numbers.Any(number => number % 2 == 0);

Console.WriteLine($"Has even numbers: {hasEvenNumbers}");

var total = numbers
    .Where(number => number > 2)
    .Sum();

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

