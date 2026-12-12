using GitHubMCPServer;
using GitHubMCPServer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// 1. Configuration is read from the folder of the executable,
//    because an MCP client can start the server from any directory
builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables();

// 2. Logs go to stderr: with the stdio transport, stdout is reserved for MCP messages
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

// 3. Settings are checked when the server starts, so a missing value fails right away
builder.Services.AddOptions<GitHubOptions>()
    .Bind(builder.Configuration)
    .Validate(options => !string.IsNullOrWhiteSpace(options.GitHubApiKey), "GitHubApiKey is missing. Set it with user secrets.")
    .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _), "BaseUrl must be a full URL.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.GitHubUsername), "GitHubUsername is missing.")
    .Validate(options => options.ProjectNumber > 0, "ProjectNumber is missing.")
    .ValidateOnStart();

// 4. The GitHub API service, with its own HttpClient
builder.Services.AddHttpClient<GitHubApiService>();

// 5. The MCP server: talks over stdin/stdout and finds the tools marked with [McpServerToolType]
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

await app.RunAsync();
