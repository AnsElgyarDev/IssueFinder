namespace IssueFinder.Api.Issues;

public record IssueResult(
    string Title, string Url, DateTimeOffset CreatedAt,
    Repository Repository, LabelList? Labels);

public record Repository(
    string NameWithOwner, int StargazerCount, DateTimeOffset? PushedAt);

public record LabelList(Label[] Nodes);

public record Label(string Name);