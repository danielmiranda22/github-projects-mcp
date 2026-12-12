namespace GitHubMCPServer;

/// <summary>Settings needed to talk to GitHub, read from appsettings.json and user secrets.</summary>
public sealed class GitHubOptions
{
    // Secret: set it with user secrets or an environment variable, never in appsettings.json
    public string GitHubApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = string.Empty;

    // Numeric id of the GitHub user that owns the project (not the username)
    public long UserId { get; set; }

    // The number at the end of the project URL
    public int ProjectNumber { get; set; }
}
