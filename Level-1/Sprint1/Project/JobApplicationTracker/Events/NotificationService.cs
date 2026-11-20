namespace JobApplicationTracker.Events;

public class NotificationService
{
    public void CompanyApproved(object? sender, CompanyApprovedEventArgs e) => 
    Console.WriteLine($"Company {e.Company.Name} has been approved.");

    public void ApplicationSubmitted(object? sender, ApplicationSubmittedEventArgs e) => 
    Console.WriteLine($"Application #{e.Application.Id} has been submitted.");

    public void ApplicationStatusChanged(object? sender, ApplicationStatusChangedEventArgs e) => 
    Console.WriteLine($"Application #{e.Application.Id}: {e.OldStatus} -> {e.NewStatus}");
}