using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables();

var githubApiKey = builder.Configuration["GitHubApiKey"];
var baseUrl = builder.Configuration["BaseUrl"];
var workspaceId = builder.Configuration["Workspace"];
var projectId = builder.Configuration["ProjectId"];

if (string.IsNullOrEmpty(githubApiKey)
    || string.IsNullOrEmpty(baseUrl)
    || string.IsNullOrEmpty(workspaceId)
    || string.IsNullOrEmpty(projectId))
{
    throw new InvalidOperationException(
        "GitHubApiKey, BaseUrl, Workspace, and ProjectId must be set in appsettings.json or user secrets.");
}

var app = builder.Build();

app.Run();
