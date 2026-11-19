
using JobApplicationTracker.Data;
using JobApplicationTracker.Enums;
using JobApplicationTracker.Models;
using JobApplicationTracker.Services;

namespace JobApplicationTracker.Presentation;

public class JobPresentation
{
    private readonly JobService _service;

    public JobPresentation(DataContext context)
    {
        _service = new JobService(context);
    }

    private void _PrintSubMenu()
    {
        Console.WriteLine("\n========== Job Management ==========");
        Console.WriteLine("  1. Add");
        Console.WriteLine("  2. Update");
        Console.WriteLine("  3. List");
        Console.WriteLine("  4. Remove");
        Console.WriteLine("  5. Get");
        Console.WriteLine("  6. Search By Title");
        Console.WriteLine("  7. Search By Minimum Salary");
        Console.WriteLine("  8. Search By Criteria");
        Console.WriteLine("  9. Sort By Salary (Ascending)");
        Console.WriteLine(" 10. Sort By Salary (Descending)");
        Console.WriteLine(" 11. Sort By Title");
        Console.WriteLine("  0. Back");
        Console.WriteLine("====================================");
    }

    private int _ReadId()
    {
        Console.Write("Enter job ID: ");
        int id;

        while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            Console.Write("Invalid job ID, try again: ");

        return id;
    }

    private string _ReadTitle()
    {
        Console.Write("Enter job title: ");
        string title = Console.ReadLine()!;

        while (string.IsNullOrWhiteSpace(title))
        {
            Console.Write("Invalid job title, try again: ");
            title = Console.ReadLine()!;
        }

        return title.Trim();
    }

    private decimal _ReadMinimumSalary()
    {
        Console.Write("Enter minimum salary: ");
        decimal minimumSalary;

        while (!decimal.TryParse(Console.ReadLine(), out minimumSalary) || minimumSalary < 0)
            Console.Write("Invalid salary, try again: ");

        return minimumSalary;
    }

    private void _Add()
    {
        Console.Write("Enter job title: ");
        string title = Console.ReadLine()!;

        Console.Write("Enter job description: ");
        string description = Console.ReadLine()!;

        Console.Write("Enter salary: ");
        decimal salary;

        while (!decimal.TryParse(Console.ReadLine(), out salary))
            Console.Write("Invalid salary, try again: ");

        Console.Write("Enter location: ");
        string location = Console.ReadLine()!;

        Console.Write("Enter company ID: ");
        int companyId;

        while (!int.TryParse(Console.ReadLine(), out companyId))
            Console.Write("Invalid company ID, try again: ");

        Console.Write("Enter recruiter ID: ");
        int recruiterId;

        while (!int.TryParse(Console.ReadLine(), out recruiterId))
            Console.Write("Invalid recruiter ID, try again: ");

        _service.Add(title, description, salary, location, companyId, recruiterId);

        Console.WriteLine("\nJob added successfully.");
    }

    private void _Update()
    {
        int id = _ReadId();

        Console.Write("Enter new job title: ");
        string title = Console.ReadLine()!;

        Console.Write("Enter new job description: ");
        string description = Console.ReadLine()!;

        Console.Write("Enter new salary: ");
        decimal salary;

        while (!decimal.TryParse(Console.ReadLine(), out salary))
            Console.Write("Invalid salary, try again: ");

        Console.Write("Enter new location: ");
        string location = Console.ReadLine()!;

        Console.Write("Enter new company ID: ");
        int companyId;

        while (!int.TryParse(Console.ReadLine(), out companyId))
            Console.Write("Invalid company ID, try again: ");

        Console.Write("Enter new recruiter ID: ");
        int recruiterId;

        while (!int.TryParse(Console.ReadLine(), out recruiterId))
            Console.Write("Invalid recruiter ID, try again: ");

        bool isUpdated = _service.Update(id, title, description, salary, location, companyId, recruiterId);

        Console.WriteLine(isUpdated ? "Job updated successfully." : "Job not found.");
    }

    private void _Remove()
    {
        int id = _ReadId();

        bool isRemoved = _service.Remove(id);

        Console.WriteLine(isRemoved ? "Job removed successfully." : "Job not found.");
    }

    private void _Get()
    {
        int id = _ReadId();

        Job? job = _service.GetById(id);

        if (job is null)
        {
            Console.WriteLine("No job found.");
            return;
        }

        _Print([job]);
    }

    private void _Print(IEnumerable<Job> jobs)
    {
        bool hasJobs = false;

        Console.WriteLine();
        Console.WriteLine($"{"ID",-5} {"Title",-20} {"Salary",-12} {"Location",-15} {"Is Open",-10} {"Company ID",-12} {"Recruiter ID",-12}");
        Console.WriteLine("----------------------------------------------------------------------------------------------");

        foreach (var job in jobs)
        {
            hasJobs = true;
            Console.WriteLine($"{job.Id,-5} {job.Title,-20} {job.Salary,-12:F2} {job.Location,-15} {job.IsOpen,-10} {job.CompanyId,-12} {job.RecruiterId,-12}");
        }

        if (!hasJobs)
            Console.WriteLine("No jobs found.");
    }

    private void _SearchByTitle()
    {
        string title = _ReadTitle();

        var jobs = _service.SearchByTitle(title);

        _Print(jobs);
    }

    private void _SearchByMinimumSalary()
    {
        decimal minimumSalary = _ReadMinimumSalary();

        var jobs = _service.SearchByMinimumSalary(minimumSalary);

        _Print(jobs);
    }

    private void _SearchByCriteria()
    {
        string title = _ReadTitle();
        decimal minimumSalary = _ReadMinimumSalary();

        var jobs = _service.SearchByCriteria(title, minimumSalary);

        _Print(jobs);
    }

    private void _SortBySalaryAscending()
    {
        var jobs = _service.SortBySalaryAscending();

        _Print(jobs);
    }

    private void _SortBySalaryDescending()
    {
        var jobs = _service.SortBySalaryDescending();

        _Print(jobs);
    }

    private void _SortByTitle()
    {
        var jobs = _service.SortByTitle();

        _Print(jobs);
    }

    public void Start()
    {
        while (true)
        {
            Console.Clear();
            _PrintSubMenu();

            byte choice;

            Console.Write("\nChoose: ");

            while (!byte.TryParse(Console.ReadLine(), out choice))
                Console.Write("Invalid choice, try again: ");

            try
            {
                switch ((JobOperation)choice)
                {
                    case JobOperation.Add:
                        _Add();
                        break;

                    case JobOperation.Update:
                        _Update();
                        break;

                    case JobOperation.List:
                        _Print(_service.List());
                        break;

                    case JobOperation.Remove:
                        _Remove();
                        break;

                    case JobOperation.Get:
                        _Get();
                        break;

                    case JobOperation.SearchByTitle:
                        _SearchByTitle();
                        break;

                    case JobOperation.SearchByMinimumSalary:
                        _SearchByMinimumSalary();
                        break;

                    case JobOperation.SearchByCriteria:
                        _SearchByCriteria();
                        break;

                    case JobOperation.SortBySalaryAscending:
                        _SortBySalaryAscending();
                        break;

                    case JobOperation.SortBySalaryDescending:
                        _SortBySalaryDescending();
                        break;

                    case JobOperation.SortByTitle:
                        _SortByTitle();
                        break;

                    case JobOperation.Back:
                        return;

                    default:
                        Console.WriteLine("Invalid operation.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}
