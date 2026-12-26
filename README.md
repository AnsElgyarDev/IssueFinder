# IssueFinder

Find open source issues worth contributing to, filtered by language, labels, stars and repository activity.

![IssueFinder search page](docs/screenshot.png)

## Features

- Search issues or pull requests across public GitHub repositories
- Filter by status, assignee, labels, language, author, stars and recent repo activity
- Result cards with repo description, topics, labels, comments and last update
- At most 2 results per repository in each batch, for more variety
- **Load more** pagination and shareable search URLs

## Architecture

```mermaid
flowchart TD
    UI["Web page<br/>wwwroot/index.html"] -->|"GET /api/filters<br/>GET /api/issues"| API["ASP.NET Core Minimal API<br/>Program.cs"]
    API --> Catalog["FilterCatalog<br/>available filters"]
    API --> Cache["Memory cache<br/>15 minutes"]
    Cache -->|on a miss| Client["GitHubClient<br/>pagination and filtering"]
    Client --> Builder["QueryBuilder<br/>filters to search query"]
    Client --> GitHub["GitHub GraphQL API"]
```

| Part | What it does |
|---|---|
| `FilterCatalog` | Defines the filters once; the page draws them from `/api/filters` |
| `QueryBuilder` | Turns the chosen filters into a GitHub search query and rejects unsafe input |
| `GitHubClient` | Calls GitHub, applies the star and activity filters, and returns a cursor for the next batch |
| Memory cache | Avoids calling GitHub again for the same search |
| `index.html` | Plain HTML, CSS and JavaScript with no build step |

## Project structure

```
IssueFinder.Api/
├── Program.cs
├── GitHub/     GitHubClient.cs, QueryBuilder.cs
├── Issues/     FilterCatalog.cs, IssueFilter.cs, IssueResult.cs
└── wwwroot/    index.html
```

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and a [GitHub fine-grained token](https://github.com/settings/personal-access-tokens) with read-only access to public repositories.

```bash
git clone https://github.com/AnsElgyarDev/IssueFinder.git
cd IssueFinder
dotnet user-secrets set "GitHub:Token" "YOUR_TOKEN" --project IssueFinder.Api
dotnet run --project IssueFinder.Api
```

Open the URL shown in the terminal. Never commit your token.

## API

```
GET /api/filters
GET /api/issues?type=issue&state=open&language=csharp&label=help+wanted&assignee=none&minStars=100&activeWithinDays=30
```

`/api/issues` returns `{ "items": [...], "nextCursor": "..." }`. Send `nextCursor` back as `after` to get the next batch.

## Limitations

- Stars and repo activity are filtered after GitHub returns results, so strict filters can return small batches.
- All users of one running instance share the token's GitHub rate limit.
- Free text search is not supported yet.

## Contributing

Issues and pull requests are welcome.