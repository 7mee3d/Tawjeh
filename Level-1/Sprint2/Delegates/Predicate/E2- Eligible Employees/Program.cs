var salaries = new List<decimal>
{
    2500, 4000, 5500, 3000, 7000, 1800
};

Predicate<decimal> predicate = (salary) => salary >= 4000;

int count = 0 ; 

foreach (var salary in salaries)
    if (predicate(salary)){
        System.Console.WriteLine(salary);
        ++count;
    }


System.Console.WriteLine($"Count Employee : {count}");