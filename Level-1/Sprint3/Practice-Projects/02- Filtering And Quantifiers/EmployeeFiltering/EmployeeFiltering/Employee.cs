namespace EmployeeFiltering.Models;

public record Employee(
    int Id,
    string Name,
    string Department,
    decimal Salary,
    bool IsActive
);