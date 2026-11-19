namespace JobApplicationTracker.Enums;

public enum JobOperation : byte
{
    Back,
    Add,
    Update,
    List,
    Remove,
    Get,
    SearchByTitle,
    SearchByMinimumSalary,
    SearchByCriteria,
    SortBySalaryAscending,
    SortBySalaryDescending,
    SortByTitle
}