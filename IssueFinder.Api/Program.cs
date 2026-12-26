using IssueFinder.Api.GitHub;
using IssueFinder.Api.Issues;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/filters", () => FilterCatalog.All);
app.MapGet("/api/query", ([AsParameters] IssueFilter filter) => QueryBuilder.Build(filter));

app.Run();