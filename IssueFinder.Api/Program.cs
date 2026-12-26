using System.Net.Http.Headers;
using IssueFinder.Api.GitHub;
using IssueFinder.Api.Issues;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

var token = builder.Configuration["GitHub:Token"]
    ?? throw new InvalidOperationException("GitHub:Token is missing");

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<GitHubClient>(http =>
{
    http.BaseAddress = new Uri("https://api.github.com/");
    http.DefaultRequestHeaders.UserAgent.ParseAdd("IssueFinder");
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/filters", () => FilterCatalog.All);

app.MapGet("/api/issues", async (
    [AsParameters] IssueFilter filter, GitHubClient github,
    IMemoryCache cache, CancellationToken ct) =>
{
    var key = $"{QueryBuilder.Build(filter)}|{filter.MinStars}|{filter.ActiveWithinDays}|{filter.After}";

    return await cache.GetOrCreateAsync(key, async entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
        return await github.SearchAsync(filter, ct);
    });
});

app.Run();