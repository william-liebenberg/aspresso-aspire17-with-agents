---
title: Aspire 17 meetup talk with the "Aspresso" coffee demo and AI-agent workflow
status: in-progress
created: 2026-11-30
summary: Build a .NET 11 coffee-shop demo ("Aspresso") orchestrated by Aspire 17, with planted bugs an AI coding agent finds and fixes live through Aspire skills, the Aspire MCP server and resource MCP servers, plus the slide content, speaker notes and a minute-by-minute demo script.
---

# Espresso-Driven Development: Aspire 17 + AI Coding Agents

Today this folder is empty. When this plan is done, you will have three things:

- a talk you can give: slides with speaker notes;
- a .NET 11 coffee-shop app, orchestrated by Aspire 17, that runs with `aspire start`;
- a rehearsed demo script.

In the demo, an AI coding agent (GitHub Copilot agent mode in VS Code, with the Aspire plugin and the Aspire VS Code extension) solves "the oat-milk latte mystery" and a slow menu page, using only the evidence Aspire gives it: resources, logs, traces and database queries. The story of the talk: **your agent is smart but blind. Aspire 17 lets it see your running app.**

## What changes

### The talk (≈45 min: 20 min of slides, 22 min of demo, 3 min of wrap-up)

| Part | Min | Content |
| --- | --- | --- |
| Hook | 2 | "8:59 AM. Stand-up in one minute. Oat-milk lattes are failing in production-ish." |
| Aspire in 60 s | 3 | AppHost code, dashboard, telemetry, deploy: for anyone new to Aspire |
| What's new in 17 | 7 | Redesigned dashboard, CLI, AppHost (`AddDotnetProject`, optional parameters), Go preview, stable Kubernetes, new integrations |
| Agents need eyes | 8 | `aspire agent init`, skills, a CLI built for agents, the Aspire MCP server, resource MCP servers, VS Code agent tools, the security model |
| Demo | 22 | Five short acts on Aspresso (below) |
| Wrap-up | 3 | Three takeaways, "try it tonight" commands, Q&A |

The deck is about 24 slides in `talk/slides.md`. Each slide has the same four blocks, so it can be pasted straight into PowerPoint:

```markdown
## Slide 12 — Your agent is smart but blind
**On slide:** Agents read code. Bugs live at runtime.
- 🧠 Knows C#   - 🙈 Can't see logs, traces, health
**Visual:** Robot barista blindfolded in front of an espresso machine
**Speaker notes:** Ask the room: who pasted a stack trace into chat this week? ...
```

Slide outline: Title · Hook · Agenda · "The inner loop is the product" · Aspire in 60 s · 17 at a glance · Dashboard (resource table, All resources, Terminals, Mermaid export, the *Aspire Outage* easter egg) · CLI (completions, `--environment` secrets, team template/integration/skill sources, tray companion) · AppHost (Project v2 `AddDotnetProject`, `Microsoft.NET.Sdk`, `AsOptional()`, browser origins, APIs that are now stable) · "And more" (Go AppHost, Kubernetes + Helm 4, Entra ID, API Management, Azure AI client packages) · Smart but blind · Same evidence as the dashboard · `aspire agent init` · The 8 workflow skills + Copilot canvases · A CLI built for agents (`start --isolated`, `wait`, `describe`, `logs`, `docs search`, `--format Json`) · Aspire MCP server tools · Resource MCP servers · VS Code agent tools · Trust & safety (STDIO, no ports, no secrets, `ExcludeFromMcp`) · Meet Aspresso · Demo · Recap · Try it tonight · Thanks.

### The demo app: Aspresso

A small, realistic coffee shop. Every piece is there to show off a feature:

```mermaid
flowchart LR
  subgraph AppHost["Aspresso.AppHost (Aspire 17, C#)"]
    web["web<br/>Blazor: menu, order, order board"] --> orders["orders-api<br/>Minimal API + EF Core<br/>/mcp (WithMcpServer)"]
    orders --> barista["barista<br/>Minimal API: recipes"]
    orders --> db[("coffeedb<br/>PostgreSQL<br/>WithPostgresMcp")]
    orders -. Act 5 .-> redis[("cache<br/>Redis output cache")]
  end
  agent["VS Code + GitHub Copilot<br/>Aspire plugin, skills, extension"] -- "aspire CLI / aspire agent mcp / extension tools" --> AppHost
  agent -- "proxied resource MCP tools" --> db
  agent -- "proxied resource MCP tools" --> orders
```

An order goes `web → orders-api → barista` over HTTP. One request therefore makes one distributed trace across three services, with no extra plumbing for trace propagation.

The AppHost follows the Aspire 17 way of doing things: `Microsoft.NET.Sdk` with package references, not the obsolete `Aspire.AppHost.Sdk` (ASPIRE012), and path-based `AddDotnetProject`:

```csharp
#pragma warning disable ASPIREPOSTGRES001 // Postgres MCP is experimental

var builder = DistributedApplication.CreateBuilder(args);

var happyHour = builder.AddParameter("happy-hour-discount").AsOptional(); // new in 17

var coffeeDb = builder.AddPostgres("postgres").WithDataVolume()
    .AddDatabase("coffeedb");
coffeeDb.WithPostgresMcp();                      // agent can run SQL

var barista = builder.AddDotnetProject("barista", "../Aspresso.Barista/Aspresso.Barista.csproj")
    .WithHttpHealthCheck("/health");

var orders = builder.AddDotnetProject("orders-api", "../Aspresso.OrdersApi/Aspresso.OrdersApi.csproj")
    .WithReference(coffeeDb).WaitFor(coffeeDb)
    .WithReference(barista).WaitFor(barista)
    .WithEnvironment("HappyHour__Discount", happyHour)
    .WithMcpServer("/mcp")                       // stable in 17: our own tools, proxied by Aspire
    .WithHttpCommand("/admin/morning-rush", "☕ Morning rush"); // generates traffic

builder.AddDotnetProject("web", "../Aspresso.Web/Aspresso.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(orders).WaitFor(orders);

builder.Build().Run();
```

`orders-api` hosts its own MCP server (package `ModelContextProtocol.AspNetCore`). It has three tools, which show that *your* services can feed the agent too: `get_order_status(orderId)`, `get_bean_inventory()` and `get_top_drinks()`.

### The planted problems (what the agent solves on stage)

**Bug 1: the oat-milk mystery.** The menu in the database uses the slug `oat-milk`. During a "refactor", the barista's recipe book was keyed `oat`:

```csharp
// Aspresso.Barista/RecipeBook.cs (demo start state)
private static readonly Dictionary<string, MilkRecipe> Milks = new()
{
    ["whole"] = new(Steam: 65), ["skim"] = new(Steam: 60), ["oat"] = new(Steam: 55),
};
public MilkRecipe GetMilk(string slug) => Milks[slug]; // KeyNotFoundException: 'oat-milk'
```

Ordering any oat-milk drink returns a 500 from `barista`. The order is marked `Spilled` and the web page shows "☕ Your drink was spilled". The dashboard shows an error badge, and the trace shows the exception across all three services. Whole and skim milk keep working, so the health checks stay green. This matches the docs: passing health checks alone do not prove that a failing request is fixed.

**Bug 2: the slow menu.** `GET /menu` loads the ingredients of each drink with one query per drink (N+1). A trace shows about 15 database spans, and p95 latency shows up on the new *All resources* page.

```csharp
foreach (var drink in drinks) // N+1: one round trip per drink
    drink.Ingredients = await db.Ingredients.Where(i => i.DrinkId == drink.Id).ToListAsync();
```

### The demo, act by act (in `talk/demo-script.md`)

Each act has: the exact prompt, what the agent is expected to do (the skill or tool it uses), what to point at on screen, and a manual fallback command in case the agent goes off-script.

| Act | Prompt (Copilot Chat, agent mode) | Aspire 17 feature shown |
| --- | --- | --- |
| 0. Setup (1 min) | *(you type, in the integrated terminal)* `aspire agent init --agents copilot --skills aspire,playwright-cli --scope project --mcp` | Agent init, plugin + skills, the generated `.vscode/mcp.json` |
| 1. Wake up (3 min) | "Use #aspireStartAppHost to start my AppHost in debug mode, then show me the resource status." | VS Code extension agent tools, new dashboard home, All resources, `aspire describe --format mermaid` |
| 2. Oat-milk mystery (7 min) | "Customers say oat-milk lattes fail. Investigate with traces and logs, fix it, add a regression test, then repeat the order and show me the new trace." | `aspire-monitoring` skill, `list_traces`/`list_structured_logs`, resource restart, verification by a new trace. Optional beat: "Attach the debugger to barista" (`aspire_resource_debug`, no restart) with a breakpoint in `RecipeBook.GetMilk` |
| 3. Ask the coffee shop (4 min) | "How much oat milk is left, and what are today's top 3 drinks?" | Resource MCP: Postgres `query` + our `orders-api` tools; `aspire mcp tools` / `aspire mcp call` shown in the integrated terminal |
| 4. Slow menu (5 min) | "The menu page feels slow. Analyze HTTP request performance for orders-api and fix the cause." | Trace analysis (N+1), EF Core `Include` fix, p95 before/after |
| 5. Bonus, if time (2 min) | "Add a Redis output cache for the menu." | Agent uses `list_integrations`/`get_integration_docs`, edits the AppHost, Redis output cache |
| Closer | Press **O** on the resource graph | *Aspire Outage* arcade game: a laugh to end on |

Before each act, click **☕ Morning rush** in the dashboard, so the agent has fresh telemetry to look at.

## Steps

- [x] 1. Run `git init` with a `.gitignore` for .NET. Scaffold with `aspire new aspire-starter -n Aspresso -o . --suppress-agent-init` (net11.0), then rename and reshape it into `src/Aspresso.{AppHost,ServiceDefaults,OrdersApi,Barista,Web}` and `tests/Aspresso.Tests` in `Aspresso.slnx`. Check that the AppHost uses `Microsoft.NET.Sdk` + `AddDotnetProject`; if the template still emits the legacy model, convert it by hand. Done when `dotnet build` is clean.
- [x] 2. `Aspresso.OrdersApi`: EF Core on Npgsql through the Aspire client integration. Entities `Drink`, `Ingredient`, `MilkOption`, `Order`, `BeanInventory`, created at startup with `EnsureCreated` plus seed data (8 drinks, the milks `whole`/`skim`/`oat-milk`, 3 bean origins). Endpoints: `GET /menu`, `POST /orders`, `GET /orders/{id}`, `GET /orders/board`, `POST /admin/morning-rush`, and the optional happy-hour discount.
- [x] 3. Add the MCP server to `orders-api` (`ModelContextProtocol.AspNetCore`, `app.MapMcp("/mcp")`) with the three tools.
- [x] 4. `Aspresso.Barista`: `POST /brew` validates the recipe and simulates brewing time; a custom `ActivitySource` adds "pulling shot" / "steaming milk" spans to the traces. Register the source in `ServiceDefaults`.
- [x] 5. `Aspresso.Web`: a Blazor page with a coffee theme (menu cards, milk picker, order button, a live order board that refreshes every 2 s).
- [x] 6. Write `AppHost.cs` as shown above. Confirm the API names (`WithPostgresMcp`, `WithMcpServer`, `WithHttpCommand`, `AsOptional`) with `aspire docs api search` against 17.0.0.
- [x] 7. Add the two planted problems exactly as described, each with a `// DEMO:` marker comment that is removed in the solution branch.
- [x] 8. `tests/Aspresso.Tests`: an `Aspire.Hosting.Testing` test that a whole-milk latte reaches `Ready`. On the demo branch it passes; the agent adds the oat-milk test live.
- [x] 9. Commit the state as tag `demo-start`. Create branch `demo-solution` with both fixes, the oat-milk regression test and Redis output caching (`Aspire.StackExchange.Redis.OutputCaching`), so you can skip ahead if an act fails.
- [x] 10. Write `README.md`: prerequisites (.NET 11 SDK, Aspire CLI 17, Docker, VS Code with GitHub Copilot and the Aspire extension v1.25.0 or later), how to run, and how to reset the demo (`git checkout demo-start` + `aspire stop`, plus deleting the volume if needed).
- [x] 11. Write `talk/slides.md` (≈24 slides with on-slide text, a visual cue and speaker notes, following the outline above) and `talk/abstract.md` (meetup title, a 120-word abstract, a placeholder for the speaker bio, the takeaways).
- [x] 12. Write `talk/demo-script.md`: a pre-flight checklist (Docker running, `aspire doctor`, images pre-pulled, VS Code workspace trusted, Copilot Chat in agent mode with the Aspire tools enabled, editor and chat font size, notifications off, `aspire tray start`), then for each act the prompt, the expected agent path, what to point at, the fallback command, and a time budget.

## How it is verified

> [!NOTE]
> Deviations found while verifying: the Postgres MCP resource is `coffeedb-mcp` and its SQL tool is `execute_sql` (not `coffeedb` / `query`); `GET /menu` makes 11 spans on `demo-start` (3 after the fix), not about 15; the HTTP command is named `morning-rush` (`aspire resource orders-api morning-rush`); the tests use a throwaway database instead of the dev data volume. The slides and the demo script use these values.

- [x] `dotnet build Aspresso.slnx` has no warnings from Aspire obsoletion (no ASPIRE012/CS0618).
- [x] `dotnet test` passes on `demo-start` and on `demo-solution` (the solution branch includes the oat-milk test).
- [x] `aspire start` then `aspire wait` brings every resource to healthy; `aspire describe --format mermaid` prints the graph.
- [x] `aspire mcp tools` lists the Postgres tools and the three `orders-api` tools; `aspire mcp call coffeedb query --input '{"sql":"SELECT name FROM drinks LIMIT 3"}'` returns rows.
- [x] On `demo-start`: an oat-milk order produces a failing trace across `web → orders-api → barista`, with `KeyNotFoundException: 'oat-milk'` in the structured logs; a `GET /menu` trace shows the N+1 spans.
- [ ] *(Waiting for the speaker: VS Code Insiders and the Aspire extension 1.26.0 are installed on this machine.)* A full rehearsal of acts 0–5 in VS Code with GitHub Copilot agent mode: each act ends successfully within its time budget. Record the prompts that worked, and any changes to them, in `talk/demo-script.md`.

## Decisions

| Decision | Choice | Why |
| --- | --- | --- |
| Talk length | About 45 minutes, all five acts | Confirmed in review |
| Agent on stage | VS Code + GitHub Copilot (agent mode) | Confirmed in review: shows the VS Code agent tools (`#aspireStartAppHost`, attaching the debugger) on top of skills and MCP; Copilot CLI remains a backup |
| Service-to-service call | HTTP from `orders-api` to `barista` (no queue) | One distributed trace with no hand-made context propagation, which keeps the demo easy to read |
| Redis | Added by the agent in bonus Act 5, already present in `demo-solution` | Shows the agent using integration docs; the app starts simple |
| AI inside the app | None (no OpenAI or Foundry calls) | The talk is about agents helping the *developer*; no cloud keys or costs to demo |
| Slide format | Markdown content with speaker notes (`talk/slides.md`), not a generated `.pptx` | Confirmed in review |
| Demo safety net | Tag `demo-start` + branch `demo-solution` | Recover from a failing act in seconds |

## Risks

- **Agents are not deterministic on stage.** Limited by rehearsed prompts, a fallback command for every act, and the `demo-solution` branch.
- **Package versions for .NET 11** (Npgsql EF Core provider, `ModelContextProtocol.AspNetCore`) may lag behind. Step 1 checks this first; if one is missing, fall back to `Aspire.Npgsql` with Dapper, or to `net10.0` for that one project.
- **Postgres MCP is experimental** (`ASPIREPOSTGRES001`), so its tool names may differ from the docs. Step 6 and the verification confirm them with `aspire mcp tools`.
- **VS Code is not on PATH on this machine.** Before rehearsal, confirm that VS Code, GitHub Copilot and the Aspire extension (v1.25.0 or later, needed for attaching the debugger) are installed; if VS Code is unavailable, the same prompts work in Copilot CLI (1.0.105, installed).
- **Conference Wi-Fi.** Images are pre-pulled and packages restored before the talk; the agent's model still needs network access, so a hotspot is listed in the pre-flight checklist.

## Out of scope

- Deploying Aspresso (Kubernetes, Azure). It is covered on slides only.
- Go or TypeScript AppHosts. Slide only.
- Visual design of the deck (theme, images): the slides give visual cues; you apply the theme in PowerPoint.

<details><summary>Sources used for the talk content</summary>

- What's new in Aspire 17.0 (released Nov 17, 2026): dashboard redesign, CLI sources and tray, `AddDotnetProject`/ASPIRE012, `AsOptional`, `WithMcpServer` now stable, new integrations, breaking changes.
- AI coding agents: `aspire agent init`, the agent-friendly CLI commands, the VS Code LM tools, the suggested first prompts.
- Aspire skills: plugin `aspire@aspire-skills`, the 8 workflow skills, the Copilot canvases, `playwright-cli`/`dotnet-inspect`.
- Aspire MCP server: `aspire agent mcp`, the tool list, `ExcludeFromMcp`, the STDIO security model.
- Resource MCP servers: `WithPostgresMcp`, `WithMcpServer`, `aspire mcp tools` / `aspire mcp call`.
- Local environment: .NET SDK 11.0.100, Aspire CLI 17.0.0, Docker 29.9.3, Copilot CLI 1.0.105.
</details>
