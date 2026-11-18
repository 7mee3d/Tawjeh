public class Program
{
    private static void PrinGrade(double grade)
    {
        if (grade < 0 || grade > 100)
        {
            System.Console.WriteLine("Grade invalid");
            return;
        }

        System.Console.WriteLine($"Grade : {grade}");
    }

    private static void Main(string[] args)
    {
        // Action<double> action = PrinGrade;

        Action<double> action = (grade) =>
        {
            if (grade < 0 || grade > 100)
            {
                System.Console.WriteLine("Grade invalid");
                return;
            }

            System.Console.WriteLine($"Grade : {grade}");
        };
        action(0);
        action(-1);
        action(10);
        action(100);
        action(150);
    }
}