

List<Employee> team = new List<Employee>
{
    new Employee { Name = "Sara", YearsOfExperience = 2 },
    new Employee { Name = "Omar", YearsOfExperience = 7 },
    new Employee { Name = "Khaled", YearsOfExperience = 4 }
};

Comparison<Employee> comparison = (e1, e2) =>
{
    var result = e2.YearsOfExperience.CompareTo(e1.YearsOfExperience);

    if (result == 0)
        return e1.Name.CompareTo(e2.Name);

    return result;

};

team.Sort(comparison);

foreach(var item in team)
{
    System.Console.WriteLine(item);
}

class Employee
{
    public string Name { get; set; }
    public int YearsOfExperience { get; set; }

    public override string ToString()
    {
        return $"{Name} - {YearsOfExperience}";
    }
}


