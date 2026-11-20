using JobApplicationTracker.Models;

namespace JobApplicationTracker.Events;

public class ApplicationSubmittedEventArgs : EventArgs
{
    public Application Application { get; }
    public Job Job { get; }
    public Candidate Candidate { get; }

    public ApplicationSubmittedEventArgs(Application application,Job job,Candidate candidate)
    {
        this.Application = application;
        this.Job = job;
        this.Candidate = candidate;
    }
}