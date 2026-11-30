# Espresso-Driven Development: Aspire 17 + AI Coding Agents

**Format:** talk with live demo, about 45 minutes (20 min of slides, 22 min of demo, 3 min of wrap-up and Q&A)

## Abstract

It's 8:59 AM, oat-milk lattes are failing, and every health check is green. Your AI coding agent knows your code, but it can't see your running app, so you end up pasting stack traces into chat. Aspire 17 changes that. After a quick tour of what's new (a redesigned dashboard, path-based project resources, a friendlier CLI with a tray companion, Go AppHosts in preview and stable Kubernetes deployment), we give an agent eyes: `aspire agent init`, Aspire skills, a CLI built for agents, the Aspire MCP server, resource MCP servers and the new VS Code agent tools. Then, live, GitHub Copilot solves the oat-milk mystery and a slow menu in "Aspresso", a small coffee shop, using only the logs, traces and database queries Aspire gives it.

## Speaker bio

*(Placeholder: two or three sentences about the speaker: role, company, what they build with .NET and Aspire, and where to find them online. Add a photo for the meetup page.)*

## Takeaways

1. **Aspire 17 sharpens the inner loop**: the new dashboard (All resources, p95 latency, Mermaid export), Project v2 with `AddDotnetProject`, optional parameters and team sources in the CLI.
2. **Give your agent eyes**: one `aspire agent init` sets up skills (and the optional MCP server), so the agent reads the same logs, traces and health as the dashboard and proves a fix with a new trace, not a green health check.
3. **Your services can be tools**: with `WithMcpServer` and `WithPostgresMcp`, the agent can query your database and your own APIs, while STDIO transport, `ExcludeFromMcp` and tool confirmations keep you in control.
