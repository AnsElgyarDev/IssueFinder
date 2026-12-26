namespace IssueFinder.Api.Issues;

public record IssueFilter(
    string? Type, string? State, string? Language,
    string[]? Label, string? Assignee, string? Author, string? Sort,
    int? MinStars, int? ActiveWithinDays, string? After);