
namespace LinqAdvancedPractice.Examples;

public static class PerformanceExample
{
    public static void Run()
    {
        Console.WriteLine("\n========== LINQ PERFORMANCE ==========");

        var numbers = Enumerable.Range(1, 10);

        var hasEvenNumbers = numbers.Any(number => number % 2 == 0);

        Console.WriteLine($"Has even numbers: {hasEvenNumbers}");

        var expensiveNumbers = numbers
            .Where(number => number > 5);

        var count = expensiveNumbers.Count();
        var firstNumber = expensiveNumbers.FirstOrDefault();

        Console.WriteLine($"Count: {count}");
        Console.WriteLine($"First number: {firstNumber}");

        var materializedNumbers = expensiveNumbers.ToList();

        Console.WriteLine(
            $"Materialized count: {materializedNumbers.Count}");

        var linqTotal = numbers
            .Where(number => number > 5)
            .Sum();

        var foreachTotal = 0;

        foreach (var number in numbers)
        {
            if (number > 5)
            {
                foreachTotal += number;
            }
        }

        Console.WriteLine($"LINQ total: {linqTotal}");
        Console.WriteLine($"foreach total: {foreachTotal}");

        var evenNumberStrings = numbers
            .Where(number => number % 2 == 0)
            .Select(number => $"Number: {number}")
            .ToList();

        Console.WriteLine("\nEven number strings:");

        foreach (var item in evenNumberStrings)
        {
            Console.WriteLine(item);
        }
    }
}
