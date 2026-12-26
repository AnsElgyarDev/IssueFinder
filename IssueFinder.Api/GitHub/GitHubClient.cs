using IssueFinder.Api.Issues;
using System.Text.Json;

namespace IssueFinder.Api.GitHub;

public class GitHubClient(HttpClient http)
{
    private const string SearchQuery = """
        query($q: String!) {
          search(type: ISSUE, query: $q, first: 100) {
            issueCount
            nodes {
              ... on Issue { title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
              ... on PullRequest { title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
            }
          }
        }
        """;

    public async Task<IEnumerable<IssueResult>> SearchAsync(IssueFilter filter, CancellationToken ct)
    {
        var q = QueryBuilder.Build(filter);
        var response = await http.PostAsJsonAsync(
            "graphql", new { query = SearchQuery, variables = new { q } }, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<SearchResponse>(ct);
        var nodes = body?.Data?.Search?.Nodes
            ?? throw new HttpRequestException("GitHub returned no search data");

        var minStars = filter.MinStars ?? 0;
        DateTimeOffset? since = filter.ActiveWithinDays is int days and > 0 and <= 365
            ? DateTimeOffset.UtcNow.AddDays(-days)
            : null;

        return nodes.Where(i =>
            i.Repository.StargazerCount >= minStars &&
            (since is null || i.Repository.PushedAt >= since));
    }

  private record SearchResponse(SearchData? Data);
  private record SearchData(SearchResult? Search);
  private record SearchResult(IssueResult[] Nodes);

}