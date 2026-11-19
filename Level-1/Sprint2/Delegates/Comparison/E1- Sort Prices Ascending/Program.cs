List<double> prices = new() { 199.5, 49.0, 500.0, 120.75 };

Comparison<double> comparison = (n1, n2) => n1.CompareTo(n2);

prices.Sort(comparison);

foreach (var item in prices)
{
    Console.WriteLine(item);
}