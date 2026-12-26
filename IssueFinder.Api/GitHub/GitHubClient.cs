using IssueFinder.Api.Issues;
using System.Text.Json;

namespace IssueFinder.Api.GitHub;

public class GitHubClient(HttpClient http)
{

    private const string SearchQuery = """
        query($q: String!, $after: String) {
          search(type: ISSUE, query: $q, first: 100, after: $after) {
            pageInfo { hasNextPage endCursor }
            issueCount
            nodes {
              ... on Issue { labels(first: 5) { nodes { name } } title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
              ... on PullRequest { labels(first: 5) { nodes { name } } title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
            }
          }
        }
        """;

    public async Task<IEnumerable<IssueResult>> SearchAsync(IssueFilter filter, CancellationToken ct)
    {
        var q = QueryBuilder.Build(filter);
        var minStars = filter.MinStars ?? 0;
        DateTimeOffset? since = filter.ActiveWithinDays is int days and > 0 and <= 365
            ? DateTimeOffset.UtcNow.AddDays(-days)
            : null;

        var results = new List<IssueResult>();
        string? after = null;

        for (var page = 0; page < 3 && results.Count < 20; page++)
        {
            var response = await http.PostAsJsonAsync(
                "graphql", new { query = SearchQuery, variables = new { q, after } }, ct);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<SearchResponse>(ct);
            var search = body?.Data?.Search
                ?? throw new HttpRequestException("GitHub returned no search data");

            results.AddRange(search.Nodes.Where(i =>
                i.Repository.StargazerCount >= minStars &&
                (since is null || i.Repository.PushedAt >= since)));

            if (!search.PageInfo.HasNextPage) break;
            after = search.PageInfo.EndCursor;
        }

        return results.Take(20);
    }

    private record SearchResponse(SearchData? Data);
    private record SearchData(SearchResult? Search);
    private record SearchResult(PageInfo PageInfo, IssueResult[] Nodes);
    private record PageInfo(bool HasNextPage, string? EndCursor);
}