using System.ComponentModel;
using System.Text.Json;
using GitHubMCPServer.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace GitHubMCPServer.Tools;

/// <summary>The tools the AI assistant can call. Each one only passes the request to the service.</summary>
[McpServerToolType]
public sealed class GitHubTools
{
    [McpServerTool, Description("Create one draft item (a task) on the GitHub Project board. Call it once for each task.")]
    public static async Task<string> CreateDraftItem(
        GitHubApiService gitHubApiService,
        [Description("Short title of the task")] string title,
        [Description("Description of the task, in Markdown")] string body,
        CancellationToken cancellationToken)
    {
        try
        {
            string created = await gitHubApiService.CreateDraftItemAsync(title, body, cancellationToken);

            return created;
        }
        catch (HttpRequestException error)
        {
            // Only the message of an McpException reaches the AI
            throw new McpException(error.Message);
        }
    }

    [McpServerTool, Description("List all the draft items (title and body) on the GitHub Project board.")]
    public static async Task<string> ListDraftItems(
        GitHubApiService gitHubApiService,
        CancellationToken cancellationToken)
    {
        try
        {
            List<DraftItem> drafts = await gitHubApiService.ListDraftItemsAsync(cancellationToken);
            string json = JsonSerializer.Serialize(drafts);

            return json;
        }
        catch (HttpRequestException error)
        {
            throw new McpException(error.Message);
        }
    }
}
