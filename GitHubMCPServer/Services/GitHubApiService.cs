using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace GitHubMCPServer.Services;

/// <summary>All the calls to the GitHub REST API live here.</summary>
public sealed class GitHubApiService
{
    private const string ApiVersion = "2026-03-10";

    private readonly HttpClient _httpClient;
    private readonly GitHubOptions _options;

    public GitHubApiService(HttpClient httpClient, IOptions<GitHubOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        // The base address must end with "/" so that relative paths are appended to it
        _httpClient.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/') + "/");
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.GitHubApiKey);
        _httpClient.DefaultRequestHeaders.Add("X-GitHub-Api-Version", ApiVersion);
        // GitHub rejects requests without a User-Agent
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubMCPServer");
    }

    /// <summary>Creates a draft item on the configured project and returns GitHub's JSON response.</summary>
    public async Task<string> CreateDraftItemAsync(string title, string body, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        // 1. Where to create it and what to send (this endpoint wants the numeric user id)
        long userId = await GetUserIdAsync(cancellationToken);
        string path = $"user/{userId}/projectsV2/{_options.ProjectNumber}/drafts";
        var draft = new { title, body };

        // 2. Send it
        using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(path, draft, cancellationToken);
        string responseBody = await ReadBodyAsync(response, cancellationToken);

        return responseBody;
    }

    /// <summary>All the draft items of the configured project.</summary>
    public async Task<List<DraftItem>> ListDraftItemsAsync(CancellationToken cancellationToken = default)
    {
        List<DraftItem> drafts = new();
        string? pageUrl = $"users/{_options.GitHubUsername}/projectsV2/{_options.ProjectNumber}/items?per_page=100";

        // GitHub returns the items in pages: keep going while there is a next one
        while (pageUrl is not null)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(pageUrl, cancellationToken);
            string responseBody = await ReadBodyAsync(response, cancellationToken);
            using JsonDocument page = JsonDocument.Parse(responseBody);

            // The project also holds issues and pull requests: keep only the drafts
            foreach (JsonElement item in page.RootElement.EnumerateArray())
            {
                if (item.GetProperty("content_type").GetString() != "DraftIssue")
                {
                    continue;
                }

                DraftItem draft = ReadDraft(item.GetProperty("content"));
                drafts.Add(draft);
            }

            pageUrl = NextPageUrl(response);
        }

        return drafts;
    }

    // ---- Helpers

    private async Task<long> GetUserIdAsync(CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync($"users/{_options.GitHubUsername}", cancellationToken);
        string responseBody = await ReadBodyAsync(response, cancellationToken);
        using JsonDocument user = JsonDocument.Parse(responseBody);
        long userId = user.RootElement.GetProperty("id").GetInt64();

        return userId;
    }

    // On failure, keeps GitHub's explanation in the error
    private static async Task<string> ReadBodyAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"GitHub returned {(int)response.StatusCode}: {responseBody}",
                inner: null,
                response.StatusCode);
        }

        return responseBody;
    }

    private static DraftItem ReadDraft(JsonElement content)
    {
        string title = content.GetProperty("title").GetString() ?? string.Empty;

        // A draft can have no body
        string body = string.Empty;
        if (content.TryGetProperty("body", out JsonElement bodyElement))
        {
            body = bodyElement.GetString() ?? string.Empty;
        }

        DraftItem draft = new(title, body);

        return draft;
    }

    // The Link header looks like: <https://...&after=abc>; rel="next", <https://...>; rel="prev"
    private static string? NextPageUrl(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Link", out IEnumerable<string>? headerValues))
        {
            return null;
        }

        foreach (string link in string.Join(",", headerValues).Split(','))
        {
            if (link.Contains("rel=\"next\""))
            {
                int start = link.IndexOf('<') + 1;
                int end = link.IndexOf('>');
                string nextUrl = link[start..end];

                return nextUrl;
            }
        }

        return null;
    }
}
