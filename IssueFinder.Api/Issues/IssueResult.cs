namespace IssueFinder.Api.Issues;

public record IssueResult(
    string Title, string Url, DateTimeOffset CreatedAt, Repository Repository);

public record Repository(
    string NameWithOwner, int StargazerCount, DateTimeOffset? PushedAt);