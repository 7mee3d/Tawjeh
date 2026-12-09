
# Func vs Expression

## 1. Func<T, TResult>

Func is a delegate that represents executable code.

Example:

```csharp
Func<int, bool> isEven = number => number % 2 == 0;

var numbers = new List<int> { 1, 2, 3, 4 };

var result = numbers.Where(isEven);
```

The delegate executes directly against in-memory objects.

## 2. Expression<Func<T, TResult>>

Expression represents code as an expression tree.

Example:

```csharp
Expression<Func<int, bool>> isEven =
    number => number % 2 == 0;
```

The expression can be inspected, analyzed, or translated by a provider.

## 3. Main Differences

| Func | Expression |
|---|---|
| Delegate | Expression Tree |
| Executable code | Structured representation of code |
| Used by IEnumerable operations | Used by IQueryable operations |
| Executes in memory | Can be translated by a provider |

## 4. EF Core and Query Translation

EF Core receives expression trees from IQueryable queries.

Example:

```csharp
Expression<Func<Product, bool>> predicate =
    product => product.Price > 1000;

var products = dbContext.Products.Where(predicate);
```

EF Core can analyze this expression and translate supported operations into SQL.

A Func delegate is not generally translated into SQL:

```csharp
Func<Product, bool> predicate =
    product => product.Price > 1000;
```

Using this delegate with an in-memory collection executes the predicate in memory.

## 5. Important Note

Not every expression can be translated into SQL.

Translation depends on the EF Core provider and the operations supported by it.
