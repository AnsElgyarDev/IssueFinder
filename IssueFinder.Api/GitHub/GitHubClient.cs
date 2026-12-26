using System.Text.Json;

namespace IssueFinder.Api.GitHub;

public class GitHubClient(HttpClient http)
{
    private const string SearchQuery = """
        query($q: String!) {
          search(type: ISSUE, query: $q, first: 20) {
            issueCount
            nodes {
              ... on Issue { title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
              ... on PullRequest { title url createdAt repository { nameWithOwner stargazerCount pushedAt } }
            }
          }
        }
        """;

    public async Task<JsonElement> SearchAsync(string q, CancellationToken ct)
    {
        var response = await http.PostAsJsonAsync(
            "graphql", new { query = SearchQuery, variables = new { q } }, ct);

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(ct);
    }
}