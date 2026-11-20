
using JobApplicationTracker.Data;
using JobApplicationTracker.Enums;
using JobApplicationTracker.Events;
using JobApplicationTracker.Models;

namespace JobApplicationTracker.Services;

public class ApplicationService
{
    private readonly DataContext _context;
    private readonly HashSet<(int JobId, int CandidateId)> _uniqueJobs = new();
    public event EventHandler<ApplicationSubmittedEventArgs>? ApplicationSubmitted;
    public event EventHandler<ApplicationStatusChangedEventArgs>? ApplicationStatusChanged;
    public ApplicationService(DataContext context)
    {
        _context = context;
        _AddApplications();
    }

    private void _AddApplications()
    {
        _context.Applications.Add(new Application(1, 1));
        _context.Applications.Add(new Application(2, 2));
        _context.Applications.Add(new Application(3, 3));
        _context.Applications.Add(new Application(4, 4));

        foreach (var item in _context.Applications.GetAll())
            _uniqueJobs.Add((item.JobId, item.CandidateId));
    }
    public IEnumerable<Application> List()
    {
        return _context.Applications.GetAll();
    }

    public Application? GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        return _context.Applications.GetById(id);
    }

    public void Add(int jobId, int candidateId)
    {
        var job = _context.Jobs.GetById(jobId);

        if (job is null)
            throw new ArgumentNullException(nameof(job));

        var candidate = _context.Candidates.GetById(candidateId);

        if (candidate is null)
            throw new ArgumentNullException(nameof(candidate));

        if (!job.IsOpen)
            throw new InvalidOperationException("This job is closed.");

        var company = _context.Companies.GetById(job.CompanyId);

        if (company is null || company.Status != CompanyStatus.Approved)
            throw new InvalidOperationException("The company is not approved.");

        bool isAdded = _uniqueJobs.Add((jobId, candidateId));

        if (!isAdded)
            throw new InvalidOperationException("This candidate has already applied to this job.");

        var application = new Application(jobId, candidateId);

        _context.Applications.Add(application);

        ApplicationSubmitted?.Invoke(this, new ApplicationSubmittedEventArgs(application, job, candidate)
        );
    }


    public bool Update(int id, ApplicationStatus status)
    {
        if (id <= 0)
            return false;

        var application = GetById(id);

        if (application is null)
            return false;

        var oldStatus = application.Status;

        if (oldStatus == status)
            return false;

        application.ChangeStatus(status);

        ApplicationStatusChanged?.Invoke(
            this,
            new ApplicationStatusChangedEventArgs(application, oldStatus, status)
        );

        return true;
    }

    public bool Remove(int id)
    {
        if (id <= 0)
            return false;

        var app = GetById(id);
        if (app is null)
            return false;

        bool isRemoved = _context.Applications.Remove(id);

        if (!isRemoved)
            return false;

        _uniqueJobs.Remove((app.JobId, app.CandidateId));

        return true;

    }
}
