using UniversityProjection.Models;

namespace UniversityProjection;

class Program
{
    static void Main(string[] args)
    {
        var students = new List<Student>
{
    new(1, "Ahmed", 21, "Computer Science", 3.8m,
        ["C#", "Database", "Algorithms"]),

    new(2, "Mona", 22, "Information Systems", 3.5m,
        ["SQL", "Analysis", "Statistics"]),

    new(3, "Omar", 20, "Software Engineering", 3.9m,
        ["C#", "Software Design", "Testing"]),

    new(4, "Sara", 23, "Computer Science", 3.2m,
        ["Java", "Database", "Networks"]),

    new(5, "Youssef", 21, "Business Administration", 3.6m,
        ["Accounting", "Management", "Statistics"]),

    new(6, "Nada", 22, "Information Systems", 3.9m,
        ["SQL", "Database", "Analysis"]),

    new(7, "Khaled", 24, "Software Engineering", 3.4m,
        ["C#", "Testing", "Networks"]),

    new(8, "Salma", 20, "Computer Science", 3.7m,
        ["Algorithms", "Java", "Database"]),

    new(9, "Hassan", 23, "Business Administration", 3.1m,
        ["Management", "Accounting", "Marketing"]),

    new(10, "Farah", 21, "Information Systems", 3.8m,
        ["SQL", "Statistics", "Analysis"])
};


        #region EX1 — Basic Projection

        Console.WriteLine("\n\nEX1 — Basic Projection");

        var studentsE1 = students.Select(
           s => s.Name
        );
        Console.WriteLine("\n\n");
        foreach (var item in studentsE1)
            Console.WriteLine(item);

        #endregion

        #region EX2 — Anonymous Type Projection
        Console.WriteLine("\n\nEX2 — Anonymous Type Projection");

        var studentSummary = students.Select(
            s => new
            {
                s.Name,
                s.Department,
                s.GPA
            }
        );

        Console.WriteLine("\n\n");
        foreach (var item in studentSummary)
            Console.WriteLine(item);

        #endregion

        #region EX3 — Projection to Record

        Console.WriteLine("\n\nEX3 — Projection to Record");

        var studentE3 = students.Select(
            s => new StudentDto(
                s.Name, s.Department, s.GPA
            )
        );

        Console.WriteLine("\n\n");
        foreach (var item in studentE3)
            Console.WriteLine(item);

        #endregion

        #region EX4 — Flattening with SelectMany

        Console.WriteLine("\n\nEX4 — Flattening with SelectMany");

        var courses = students.SelectMany(
            s => s.Courses
        );

        Console.WriteLine("\n\n");
        foreach (var item in courses)
            Console.WriteLine(item);

        #endregion

        #region EX5 — SelectMany with Projection 

        Console.WriteLine("\n\nEX5 — SelectMany with Projection");

        var studentAndCoruses = students.SelectMany(

            s => s.Courses,
            (student, course) => new
            {
                StudentName = student.Name,
                Course = course
            }
        );

        Console.WriteLine("\n\n");
        foreach (var item in studentAndCoruses)
            Console.WriteLine(item);

        #endregion

        #region EX6 — Basic Ordering

        Console.WriteLine("\n\nEX6 — Basic Ordering");

        var studentsOrdered = students.OrderByDescending(
            s => s.GPA
        ).Select(
            s => new
            {
                s.Name,
                s.GPA
            }
        );

        Console.WriteLine("\n\n");
        foreach (var item in studentsOrdered)
            Console.WriteLine(item);

        #endregion

        #region EX7 — Multiple Ordering

        Console.WriteLine("\n\nEX7 — Multiple Ordering");
        var studentOrderd2 = students.OrderBy(
            s => s.Department
        ).ThenByDescending(s => s.GPA);

        Console.WriteLine("\n\n");
        foreach (var item in studentsOrdered)
            Console.WriteLine(item);

        #endregion

        #region EX8 — Combined Projection and Ordering

        Console.WriteLine("\n\nEX8 — Combined Projection and Ordering");

        var topStudentReport = students.OrderByDescending(
            s => s.GPA
        ).ThenBy(s => s.Name)
        .Select(s => new
        {
            s.Name,
            s.Department,
            s.GPA
        });

    
        Console.WriteLine("\n\n");
        foreach (var item in studentsOrdered)
            Console.WriteLine(item);

        #endregion
    }

    public record StudentDto(string Name, string Department, decimal GPA);
}
