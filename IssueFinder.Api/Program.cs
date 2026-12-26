using System.Net.Http.Headers;
using IssueFinder.Api.GitHub;
using IssueFinder.Api.Issues;

var builder = WebApplication.CreateBuilder(args);

var token = builder.Configuration["GitHub:Token"]
    ?? throw new InvalidOperationException("GitHub:Token is missing");

builder.Services.AddHttpClient<GitHubClient>(http =>
{
    http.BaseAddress = new Uri("https://api.github.com/");
    http.DefaultRequestHeaders.UserAgent.ParseAdd("IssueFinder");
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
});

var app = builder.Build();

app.MapGet("/api/filters", () => FilterCatalog.All);

app.MapGet("/api/issues", (
    [AsParameters] IssueFilter filter, GitHubClient github, CancellationToken ct) =>
        github.SearchAsync(QueryBuilder.Build(filter), ct));

app.Run();