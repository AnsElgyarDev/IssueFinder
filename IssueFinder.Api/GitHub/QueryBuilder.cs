using System.Text.RegularExpressions;
using IssueFinder.Api.Issues;

namespace IssueFinder.Api.GitHub;

public static class QueryBuilder
{
    public static string Build(IssueFilter f)
    {
        var query = new List<string>
        {
            f.Type == "pr" ? "is:pr" : "is:issue",
            f.State == "closed" ? "is:closed" : "is:open",
            "archived:false"
        };

        if (IsSafe(f.Language)) query.Add($"language:\"{f.Language}\"");
        if (IsSafe(f.Author)) query.Add($"author:{f.Author}");
        if (f.Assignee == "none") query.Add("no:assignee");

        var labels = f.Label?.Where(IsSafe).Select(l => $"\"{l}\"").ToArray() ?? [];
        if (labels.Length > 0) query.Add($"label:{string.Join(",", labels)}");

        var sort = f.Sort is "updated-desc" or "comments-desc" ? f.Sort : "created-desc";
        query.Add($"sort:{sort}");
        query.Add("-label:question -label:translation -label:duplicate -label:invalid");
        
        return string.Join(' ', query);
    }

    private static bool IsSafe(string? value) =>
        value is not null && Regex.IsMatch(value, @"^[\w #+.\-]{1,50}\z");
}