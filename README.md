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
2. Note the **Project Number** from the URL (`://github.com<USERNAME>/projects/<PROJECT_NUMBER>`).

### 2. Generate a Personal Access Token (PAT)

Personal project REST endpoints require a **Classic Token**:

1. Go to GitHub **Settings** > **Developer settings** > **Personal access tokens** > **Tokens (classic)**.
2. Click **Generate new token (classic)**.
3. Select the **`project`** scope.
4. Save the token securely (never commit it to a repository).

---

## Verify Connection (cURL)

Test your token and project number by creating a draft card on your board:

**Windows (CMD)**

```cmd
curl -L -X POST ^
  -H "Accept: application/vnd.github+json" ^
  -H "Authorization: Bearer <GITHUB_TOKEN>" ^
  -H "X-GitHub-Api-Version: 2026-03-10" ^
  https://api.://github.com<USERNAME>/projectsV2/<PROJECT_NUMBER>/draft_items ^
  -d "{\"title\":\"Test task\",\"body\":\"Task description\"}"
```

**Linux / macOS / Git Bash**

```bash
curl -L -X POST \
  -H "Accept: application/vnd.github+json" \
  -H "Authorization: Bearer <GITHUB_TOKEN>" \
  -H "X-GitHub-Api-Version: 2026-03-10" \
  https://api.://github.com<USERNAME>/projectsV2/<PROJECT_NUMBER>/draft_items \
  -d '{"title":"Test task","body":"Task description"}'
```

A **`201 Created`** response confirms the card is on your board and your GitHub setup is ready.
