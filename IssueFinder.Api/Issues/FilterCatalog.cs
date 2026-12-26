namespace IssueFinder.Api.Issues;

public record FilterOption(string Value, string Label);

public record Filter(string Key, string Label, string Type, FilterOption[] Options);

public static class FilterCatalog
{
    public static readonly Filter[] All =
    [
        Select("type", "Type", ("issue", "Issues"), ("pr", "Pull Requests")),
        Select("state", "State", ("open", "Open"), ("closed", "Closed")),
       Select("language", "Language",
            ("java", "Java"), ("csharp", "C#"), ("python", "Python"),
            ("typescript", "TypeScript"), ("javascript", "JavaScript"), ("go", "Go"),
            ("rust", "Rust"), ("cpp", "C++"), ("c", "C"), ("php", "PHP"),
            ("kotlin", "Kotlin"), ("swift", "Swift"), ("ruby", "Ruby"), ("dart", "Dart")),
        Multi("label", "Labels",
            ("good first issue", "Good first issue"), ("help wanted", "Help wanted"), ("bug", "Bug")),
        Select("assignee", "Assignee", ("none", "Unassigned")),
        new("author", "Author", "text", []),
        Select("sort", "Sort",
            ("created-desc", "Newest"), ("updated-desc", "Recently updated"), ("comments-desc", "Most commented")),
        Select("minStars", "Stars", ("10", "10+"), ("100", "100+"), ("1000", "1000+")),
        Select("activeWithinDays", "Repo activity",
            ("7", "Last week"), ("30", "Last month"), ("90", "Last 3 months"))
    ];

    private static Filter Select(string key, string label, params (string Value, string Label)[] options) =>
        new(key, label, "select", ToOptions(options));

    private static Filter Multi(string key, string label, params (string Value, string Label)[] options) =>
        new(key, label, "multi", ToOptions(options));

    private static FilterOption[] ToOptions((string Value, string Label)[] options) =>
        options.Select(o => new FilterOption(o.Value, o.Label)).ToArray();
}