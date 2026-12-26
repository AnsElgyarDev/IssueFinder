namespace IssueFinder.Api.Issues;

public record IssueResult(
    int Number, string Title, string Url,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt,
    Author? Author, CommentCount Comments,
    Repository Repository, LabelList? Labels);

public record SearchPage(List<IssueResult> Items, string? NextCursor);

public record Author(string Login);

public record CommentCount(int TotalCount);

public record Repository(
    string NameWithOwner, string? Description, int StargazerCount,
    DateTimeOffset? PushedAt, Language? PrimaryLanguage, TopicList? RepositoryTopics);

public record Language(string Name, string? Color);

public record TopicList(TopicNode[] Nodes);

public record TopicNode(Topic Topic);

public record Topic(string Name);

public record LabelList(Label[] Nodes);

public record Label(string Name, string Color);