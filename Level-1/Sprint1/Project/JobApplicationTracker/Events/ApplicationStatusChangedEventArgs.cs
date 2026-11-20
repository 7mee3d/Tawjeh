using JobApplicationTracker.Models;
using JobApplicationTracker.Enums;

namespace JobApplicationTracker.Events;

public class ApplicationStatusChangedEventArgs : EventArgs
{
    public Application Application { get; }
    public ApplicationStatus OldStatus { get; }
    public ApplicationStatus NewStatus { get; }

    public ApplicationStatusChangedEventArgs(Application application, ApplicationStatus oldStatus, ApplicationStatus newStatus)
    {
        this.Application = application;
        this.OldStatus = oldStatus;
        this.NewStatus = newStatus;
    }
}