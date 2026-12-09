
using System.Linq.Expressions;

namespace LinqAdvancedPractice.Examples;

public static class FuncVsExpressionExample
{
    public static void Run()
    {
        Console.WriteLine("\n========== FUNC VS EXPRESSION ==========");

        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        Func<int, bool> funcPredicate =
            number => number % 2 == 0;

        Expression<Func<int, bool>> expressionPredicate =
            number => number % 2 == 0;

        var funcResults = numbers.Where(funcPredicate);

        Console.WriteLine("Func results:");

        foreach (var number in funcResults)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine("\nExpression Tree:");

        Console.WriteLine(expressionPredicate);

        var queryableNumbers = numbers.AsQueryable();

        var expressionResults = queryableNumbers
            .Where(expressionPredicate);

        Console.WriteLine("\nIQueryable results:");

        foreach (var number in expressionResults)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine(
            "\nNote: AsQueryable over List does not execute SQL.");
    }
}
