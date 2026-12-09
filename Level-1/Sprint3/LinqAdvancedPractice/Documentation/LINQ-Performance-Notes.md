
# LINQ Performance & Pitfalls

## 1. Any vs Count

Avoid Count() when the goal is only to check whether elements exist.

```csharp
var hasProducts = products.Any();
```

Instead of:

```csharp
var hasProducts = products.Count() > 0;
```

Any() communicates the intent and can stop after finding the first element.

## 2. Multiple Enumeration

Problem:

```csharp
var expensiveProducts = products.Where(product => product.Price > 1000);

var count = expensiveProducts.Count();
var firstProduct = expensiveProducts.FirstOrDefault();
```

The query may execute more than once.

Improvement when the results must be reused:

```csharp
var expensiveProducts = products
    .Where(product => product.Price > 1000)
    .ToList();

var count = expensiveProducts.Count;
var firstProduct = expensiveProducts.FirstOrDefault();
```

## 3. ToList vs ToArray

ToList() creates a List<T>.

ToArray() creates an array.

Use materialization when you need to execute a query immediately or reuse its results.

Avoid materializing unnecessarily.

## 4. LINQ vs foreach

LINQ:

```csharp
var total = numbers
    .Where(number => number > 0)
    .Sum();
```

foreach:

```csharp
var total = 0;

foreach (var number in numbers)
{
    if (number > 0)
    {
        total += number;
    }
}
```

LINQ often improves readability.

foreach can provide more control over execution and intermediate allocations.

Performance depends on the operation, collection, and implementation.

## 5. Intermediate Collections

Avoid creating unnecessary lists between operations.

Instead of:

```csharp
var filtered = products.Where(product => product.Price > 1000).ToList();
var names = filtered.Select(product => product.Name).ToList();
```

Use:

```csharp
var names = products
    .Where(product => product.Price > 1000)
    .Select(product => product.Name)
    .ToList();
```

## 6. Sorting

OrderBy() generally requires processing the input collection before producing ordered results.

Avoid repeatedly sorting the same data when the ordering can be reused.

## 7. Grouping

GroupBy() needs to organize elements into groups.

For large collections, grouping can consume additional memory.

Use it only when grouping is required.

## 8. Repeated Queries

Avoid executing the same expensive query multiple times.

If results need to be reused, consider materializing them once.

## Conclusion

- Prefer Any() for existence checks.
- Avoid unnecessary enumeration.
- Materialize only when needed.
- Avoid unnecessary intermediate collections.
- Understand the cost of sorting and grouping.
- Choose LINQ or foreach based on readability and measured performance.
