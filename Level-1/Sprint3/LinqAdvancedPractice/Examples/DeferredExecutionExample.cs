
using LinqAdvancedPractice.Extensions;

namespace LinqAdvancedPractice.Examples;

public static class DeferredExecutionExample
{
    public static void Run()
    {
        Console.WriteLine("\n========== DEFERRED EXECUTION ==========");

        var numbers = new List<int> { 1, 2, 3 };

        var evenNumbers = numbers.WhereCustom(number => number % 2 == 0);

        Console.WriteLine("Query created.");

        numbers.Add(4);
        numbers.Add(6);

        Console.WriteLine("Source modified before enumeration.");

        Console.WriteLine("First enumeration:");

        foreach (var number in evenNumbers)
        {
            Console.WriteLine(number);
        }

        numbers.Add(8);

        Console.WriteLine("Second enumeration:");

        foreach (var number in evenNumbers)
        {
            Console.WriteLine(number);
        }
    }
}
