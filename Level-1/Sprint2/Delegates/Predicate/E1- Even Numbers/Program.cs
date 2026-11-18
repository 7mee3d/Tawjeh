
Predicate<int> predicate = (number) => ((number & 1) == 0);

var listNumbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

foreach (var item in listNumbers)
{
    var isEven = predicate(item);

    System.Console.WriteLine($"Number : {item} , Is Even : {isEven}");

}