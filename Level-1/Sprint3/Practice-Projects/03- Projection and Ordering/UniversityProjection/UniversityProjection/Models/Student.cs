namespace UniversityProjection.Models;

public record Student(
    int Id,
    string Name,
    int Age,
    string Department,
    decimal GPA,
    List<string> Courses
);