using IssueFinder.Api.Issues;

namespace IssueFinder.Api.GitHub;

public class GitHubClient(HttpClient http)
{
    private const string SearchQuery = """
        query($q: String!, $after: String) {
          search(type: ISSUE, query: $q, first: 50, after: $after) {
            pageInfo { hasNextPage endCursor }
            nodes {
              ... on Issue {
                number title url createdAt updatedAt
                author { login }
                comments { totalCount }
                labels(first: 5) { nodes { name color } }
                repository { ...repo }
              }
              ... on PullRequest {
                number title url createdAt updatedAt
                author { login }
                comments { totalCount }
                labels(first: 5) { nodes { name color } }
                repository { ...repo }
              }
            }
          }
        }

        fragment repo on Repository {
          nameWithOwner description stargazerCount pushedAt
          primaryLanguage { name color }
          repositoryTopics(first: 4) { nodes { topic { name } } }
        }
        """;

    public async Task<SearchPage> SearchAsync(IssueFilter filter, CancellationToken ct)
    {
        var q = QueryBuilder.Build(filter);
        var minStars = filter.MinStars ?? 0;
        DateTimeOffset? since = filter.ActiveWithinDays is int days and > 0 and <= 365
            ? DateTimeOffset.UtcNow.AddDays(-days)
            : null;

        var results = new List<IssueResult>();
        var after = filter.After;

        for (var page = 0; page < 6 && results.Count < 20; page++)
        {
            var response = await http.PostAsJsonAsync(
                "graphql", new { query = SearchQuery, variables = new { q, after } }, ct);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<SearchResponse>(ct);
            var search = body?.Data?.Search
                ?? throw new HttpRequestException("GitHub returned no search data");

            foreach (var issue in search.Nodes)
            {
                var repo = issue.Repository;
                if (repo.StargazerCount < minStars || (since is not null && !(repo.PushedAt >= since)))
                    continue;

                if (results.Count(r => r.Repository.NameWithOwner == repo.NameWithOwner) < 2)
                    results.Add(issue);
            }

            after = search.PageInfo.HasNextPage ? search.PageInfo.EndCursor : null;
            if (after is null) break;
        }

        return new SearchPage(results, after);
    }

    private record SearchResponse(SearchData? Data);
    private record SearchData(SearchResult? Search);
    private record SearchResult(PageInfo PageInfo, IssueResult[] Nodes);
    private record PageInfo(bool HasNextPage, string? EndCursor);
}