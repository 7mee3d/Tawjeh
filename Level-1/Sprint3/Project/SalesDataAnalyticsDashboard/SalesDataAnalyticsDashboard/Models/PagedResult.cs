namespace SalesDataAnalyticsDashboard.Models;

public record PagedResult<T>(
    List<T> results , 
    int PageNumber , 
    int PageSize , 
    int TOtalPages
);
