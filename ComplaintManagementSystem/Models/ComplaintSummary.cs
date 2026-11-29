namespace ComplaintManagementSystem.Models;

public sealed record ComplaintSummary(
    int Total,
    int Pending,
    int InProgress,
    int Resolved,
    int Closed,
    IReadOnlyDictionary<ComplaintCategory, int> ByCategory);
