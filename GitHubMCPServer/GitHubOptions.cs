namespace GitHubMCPServer;

/// <summary>Settings needed to talk to GitHub, read from appsettings.json and user secrets.</summary>
public sealed class GitHubOptions
{
    // Secret: set it with user secrets or an environment variable, never in appsettings.json
    public string GitHubApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = string.Empty;

    // The GitHub user that owns the project. Not named "Username": Windows has a USERNAME
    // environment variable that would override it
    public string GitHubUsername { get; set; } = string.Empty;

    // The number at the end of the project URL
    public int ProjectNumber { get; set; }
}
