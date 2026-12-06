namespace SupportTickets.Models;

public record SupportTicket(
    int Id,
    string CustomerName,
    string Priority,
    string Status,
    int EstimatedHours
);