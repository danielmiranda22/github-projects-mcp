# GitHub Projects MCP Server

A custom **MCP (Model Context Protocol)** server built in **C# (.NET)** that connects an LLM directly to **GitHub Projects**.

## What It Solves

Breaking down ideas into well-structured tasks and manually creating cards on a project board takes time. This tool lets your AI assistant plan features and automatically generate detailed work items (_draft items_) directly into any GitHub Project board you use for planning.

```text
[ LLM ] ──> [ C# MCP Server ] ──> [ GitHub REST API ] ──> [ GitHub Project Board ]
```

---

## GitHub Setup

### 1. Create a GitHub Project

1. Create a new **GitHub Project** (Board view) for the repository or initiative you want to plan.
2. Note the **Project Number** from the URL (`https://github.com/users/<USERNAME>/projects/<PROJECT_NUMBER>`).

### 2. Generate a Personal Access Token (PAT)

Personal project REST endpoints require a **Classic Token**:

1. Go to GitHub **Settings** > **Developer settings** > **Personal access tokens** > **Tokens (classic)**.
2. Click **Generate new token (classic)**.
3. Select the **`project`** scope.
4. Save the token securely (never commit it to a repository).

---

## Verify Connection (cURL)

The draft item endpoint needs your **numeric user ID**, not your username. Get it from the `id` field of:

```text
https://api.github.com/users/<USERNAME>
```

Then test your token and project number by creating a draft card on your board.

**Windows (CMD)**

```cmd
curl -L -X POST ^
  -H "Accept: application/vnd.github+json" ^
  -H "Authorization: Bearer <GITHUB_TOKEN>" ^
  -H "X-GitHub-Api-Version: 2026-03-10" ^
  https://api.github.com/user/<USER_ID>/projectsV2/<PROJECT_NUMBER>/drafts ^
  -d "{\"title\":\"Test task\",\"body\":\"Task description\"}"
```

**Windows (PowerShell)**

Use `curl.exe`, because in Windows PowerShell `curl` is an alias for `Invoke-WebRequest`. The JSON is piped in (`-d "@-"`) so PowerShell does not break its quotes.

```powershell
'{"title":"Test task","body":"Task description"}' | curl.exe -L -X POST `
  -H "Accept: application/vnd.github+json" `
  -H "Authorization: Bearer <GITHUB_TOKEN>" `
  -H "X-GitHub-Api-Version: 2026-03-10" `
  https://api.github.com/user/<USER_ID>/projectsV2/<PROJECT_NUMBER>/drafts `
  -d "@-"
```

**Linux / macOS / Git Bash**

```bash
curl -L -X POST \
  -H "Accept: application/vnd.github+json" \
  -H "Authorization: Bearer <GITHUB_TOKEN>" \
  -H "X-GitHub-Api-Version: 2026-03-10" \
  https://api.github.com/user/<USER_ID>/projectsV2/<PROJECT_NUMBER>/drafts \
  -d '{"title":"Test task","body":"Task description"}'
```

A **`201 Created`** response confirms the card is on your board and your GitHub setup is ready.

---

## Configure the Server

`GitHubMCPServer/appsettings.json` holds placeholders. Set your own values in user secrets, from the repository root. They override the file and are never committed:

```text
dotnet user-secrets set GitHubApiKey <GITHUB_TOKEN> --project GitHubMCPServer
dotnet user-secrets set GitHubUsername <USERNAME> --project GitHubMCPServer
dotnet user-secrets set ProjectNumber <PROJECT_NUMBER> --project GitHubMCPServer
```

---

## Test with MCP Inspector

The [MCP Inspector](https://github.com/modelcontextprotocol/inspector) lets you call the tools from a web page, without an AI assistant. It needs [Node.js](https://nodejs.org) (check with `node --version`).

```text
cd GitHubMCPServer
npx @modelcontextprotocol/inspector dotnet run
```

In the page that opens:

1. Click **Connect**.
2. Click **List Tools**.
3. Select `list_draft_items` and click **Run Tool**. It returns the drafts on your board and changes nothing.
4. Optional: run `create_draft_item` with a test title. This **adds a card** to your board.

Stop the Inspector with `Ctrl+C` before building again, because the running server locks its `.exe`.

---

## Connect an MCP Client

Publish the server to its own folder, so a running client does not lock the files you rebuild. Then register it. Example with Claude Code, from the repository root:

```text
dotnet publish GitHubMCPServer -c Release -o <PUBLISH_FOLDER>
claude mcp add --scope user github-projects -- dotnet <PUBLISH_FOLDER>/GitHubMCPServer.dll
```

| Tool | What it does |
|---|---|
| `create_draft_item` | Creates one draft item (title and body) |
| `list_draft_items` | Lists all the draft items (title and body) |

To remove it: `claude mcp remove github-projects --scope user`
