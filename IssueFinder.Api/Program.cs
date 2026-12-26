using IssueFinder.Api.Issues;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/filters", () => FilterCatalog.All);

app.Run();