# Espresso-Driven Development: Aspire 17 + AI Coding Agents

Slide content and speaker notes for a meetup talk of about **45 minutes**: 20 minutes of slides, 22 minutes of live demo and 3 minutes of wrap-up. Each slide has the same four blocks (title, **On slide**, **Visual**, **Speaker notes**), so it can be pasted straight into PowerPoint. The theme and images are applied in PowerPoint; **Visual** is only a cue.

The story of the talk: **your agent is smart but blind. Aspire 17 lets it see your running app.**

| Part | Slides | Min | Ends at |
| --- | --- | --- | --- |
| Hook | 1–3 | 2 | 0:02 |
| Aspire in 60 s | 4–5 | 3 | 0:05 |
| What's new in 17 | 6–10 | 7 | 0:12 |
| Agents need eyes | 11–19 | 8 | 0:20 |
| Demo (Aspresso, five acts) | 20–21 | 22 | 0:42 |
| Wrap-up and Q&A | 22–24 | 3 | 0:45 |

Facts on the slides come from the Aspire 17.0 documentation (`aspire docs get <slug>`, CLI 17.0.0). The demo prompts, the expected agent path and the fallback commands are in `talk/demo-script.md`.

---

## Slide 1 — Espresso-Driven Development

**On slide:** Espresso-Driven Development
- Aspire 17 + AI coding agents
- *Your agent is smart but blind. Let's give it eyes.*
- Speaker name · meetup name · date

**Visual:** Espresso cup on a saucer, its steam forming the Aspire logo; small robot barista peeking from the side.

**Speaker notes:** Welcome. Tonight is about two things that got a lot better at the same time: Aspire 17, released in November, and the AI coding agents we all have in our editors now. In the next 45 minutes you will see a coffee shop break, and an agent fix it using only what Aspire shows it. Grab your coffee; we start with a stand-up.

---

## Slide 2 — 8:59 AM

**On slide:** 8:59 AM. Stand-up in one minute.
- ☕ Oat-milk lattes are failing in production-ish
- 🟢 Every health check is green
- 🤖 "Copilot, fix it" → *"Could you paste the stack trace?"*

**Visual:** Phone lock screen at 8:59 with a burst of notifications ("Order #1042 spilled", "Order #1043 spilled"), a half-drunk latte next to it.

**Speaker notes:** Tell it as a story. You open your laptop, the order board is full of spilled drinks, but only oat-milk ones. Whole milk works, so the health checks are green and nothing pages anyone. You ask your agent, and it asks you for logs. The agent can read every line of your code, but it cannot see the one thing that matters: what happened at runtime. Keep that in mind; it's the whole talk.

---

## Slide 3 — Today's menu

**On slide:** Today's menu
1. Aspire in 60 seconds
2. What's new in Aspire 17
3. Agents need eyes: skills, CLI, MCP, VS Code tools
4. Live demo: the oat-milk mystery and a slow menu
5. Takeaways + "try it tonight"

**Visual:** Chalkboard café menu, each agenda item priced in minutes (1 min, 7 min, 8 min, 22 min, 3 min).

**Speaker notes:** Set expectations: about twenty minutes of slides, then most of the time live, with a real agent on a real app. If the agent goes off-script, I have a fallback for each act and a solution branch, so we will still get our coffee. Questions at the end, or shout during the demo if something is unclear.

---

## Slide 4 — The inner loop is the product

**On slide:** The inner loop is the product
- Code → run → observe → fix → repeat
- Distributed apps make "run" and "observe" the hard part
- Agents now do the "fix" part… if they can observe

**Visual:** Circular coffee-loop diagram: grind (code) → brew (run) → taste (observe) → adjust (fix), with a robot hand reaching for "adjust" but blindfolded at "taste".

**Speaker notes:** Developer productivity lives in the inner loop. With one web app, running and observing is easy. With a frontend, two APIs, a database and a cache, just starting everything and finding the right log is work. Aspire was built for that loop. What's new is that the loop now has a second user: the agent. It is great at the fix step, and it needs the same observe step you have.

---

## Slide 5 — Aspire in 60 seconds

**On slide:** Aspire in 60 seconds
- **AppHost**: your app model in code (C#, TypeScript, Go preview)
- **Run**: `aspire start` brings up projects, containers and databases with their wiring
- **Observe**: dashboard with resources, logs, traces, metrics (OpenTelemetry)
- **Deploy**: the same model publishes to Docker Compose, Kubernetes, Azure…

```csharp
var db = builder.AddPostgres("postgres").AddDatabase("coffeedb");
builder.AddDotnetProject("orders-api", "../Aspresso.OrdersApi/Aspresso.OrdersApi.csproj")
       .WithReference(db).WaitFor(db);
```

**Visual:** Left: the AppHost snippet. Right: screenshot of the dashboard resource table. Arrow labelled "aspire start" between them.

**Speaker notes:** For anyone new: the AppHost is a small program that describes your app: which services, which containers, which database, and who talks to whom. `WithReference` injects connection strings and service discovery; `WaitFor` orders startup. You run it, and the dashboard shows every resource with its logs, distributed traces and metrics, with no setup of your own. The same model then drives publishing and deployment. That's all you need for the rest of the talk.

---

## Slide 6 — Aspire 17 at a glance

**On slide:** Aspire 17 at a glance (released November 2026)
- 📊 Redesigned dashboard, resource table home, Terminals page, Mermaid export
- 🛠️ CLI: completions, per-environment secrets, team sources, tray companion
- 🧩 AppHost: Project v2 (`AddDotnetProject`), optional parameters, graduated APIs
- 🐹 Go AppHosts (preview) · ☸️ stable Kubernetes · 🔐 Entra ID · 🚪 API Management
- 🤖 VS Code extension tools for coding agents

**Visual:** Five coffee cups in a row, each labelled with one area and its icon.

**Speaker notes:** The headline from the release notes: the dashboard is rebuilt around your resources, Go AppHosts are in preview, a tray companion arrives, and Kubernetes deployment is stable. Many APIs that needed an experimental-warning suppression are now stable too. Upgrade with `aspire update --self` for the CLI, then `aspire update` in your repo, and read the breaking changes first: minimum .NET is now 10 for the AppHost and Aspire packages, and the project model changed. Next four slides, one per area.

---

## Slide 7 — The new dashboard

**On slide:** The dashboard, redesigned
- **Resource table** home page; error badges open the errors in structured logs
- **All resources**: states, request activity, error rate, **p95 latency**, slowest endpoints
- **Terminals** page for interactive resource terminals
- Resource graph → **Export as Mermaid** (or `aspire describe --format mermaid`)
- Press **O** on the graph… 👾

**Visual:** Screenshot of the All resources page with the p95 tile circled; small inset of the resource graph with a Mermaid icon.

**Speaker notes:** The dashboard opens on a full-width table of resources. A shared resource pane with search, filters and grouping follows you between logs, traces and metrics. All resources is your health summary: error rate, p95, slowest endpoints, busiest resources; we will use it for the slow menu. Terminals get their own page. You can export the graph as Mermaid for a pull request. Also: SQL highlighting in the text visualizer. And the easter egg, *Aspire Outage*: press O on the resource graph and play an arcade game where your resources are the enemies; in hardcore mode, destroying one really stops it. We end the demo with it. The previous dashboard is still reachable from Settings while the new one evolves.

---

## Slide 8 — CLI updates

**On slide:** A friendlier CLI
- `aspire completions script pwsh|bash|zsh|fish`
- `aspire secret set … --environment production --envvar DB_PASSWORD`
- Team sources: templates (`--template-repository`), integrations (`integrationSources`), agent skills (`skillSources`)
- `aspire tray start`: every running AppHost in your tray (preview)

**Visual:** Terminal window with tab-completion dropdown; system tray with an Aspire icon and a small panel listing two AppHosts.

**Speaker notes:** Shell completion for Bash, Fish, PowerShell and Zsh. Secrets per environment, and you can read the value from an environment variable instead of typing it on the command line. Teams can now bring their own sources: templates from a Git repository, hosting integrations from a NuGet feed with `integrationSources` in `aspire.config.json`, and agent plugins with `skillSources`. Only use sources you trust: templates and plugins can contain executable code. The tray companion, in preview, shows every local AppHost without running `aspire ps`; it needs the native CLI install.

---

## Slide 9 — AppHost updates

**On slide:** AppHost: Project v2 and friends
- `AddDotnetProject("api", "../Api/Api.csproj")` → path-based; `AddProject<T>` deprecated
- `Microsoft.NET.Sdk` + package references; `Aspire.AppHost.Sdk` is obsolete (ASPIRE012)
- `AddParameter("happy-hour-discount").AsOptional()`: no prompt, no publish failure
- `PrimaryBrowserOrigin` / `BrowserOrigins` for CORS and redirects
- Now stable: `WithMcpServer`, `WithHttpProbe`, pipeline APIs, `WithTerminal`…

**Visual:** Before/after code diff: `AddProject<Projects.Api>("api")` struck through, `AddDotnetProject(...)` highlighted.

**Speaker notes:** The biggest change for C# AppHosts: projects are added by path with `AddDotnetProject`, from the `Aspire.Hosting.Dotnet` package. The old `AddProject<T>` APIs are deprecated, not removed. The AppHost itself becomes a normal `Microsoft.NET.Sdk` project with package references; the old SDK still works but warns with ASPIRE012, so you can migrate in stages. There's a migration page, and an agent skill for it, which we'll see. Optional parameters resolve to null when unset, so each consumer uses its own default; Aspresso's happy-hour discount is one. Browser origins resolve to the origins a browser really uses, including `*.dev.localhost` and Codespaces. And a long list of APIs graduated; remove the matching pragma suppressions after upgrading.

---

## Slide 10 — And more

**On slide:** And more in the bag
- 🐹 Go AppHosts (preview): `aspire init --language go`, templates, debugging, `aspire doctor`
- ☸️ Kubernetes packages stable · Helm 4 · existing AKS clusters
- 🔐 Microsoft Entra ID integration (preview)
- 🚪 Azure API Management integration (preview, deployment-only)
- 🧠 Azure AI client packages on the OpenAI SDK: `Aspire.Azure.AI.Extensions.OpenAI`, `Aspire.Azure.AI.Projects`

**Visual:** Coffee bag with stickers: Go gopher, Kubernetes wheel, Entra key, API gateway, OpenAI knot.

**Speaker notes:** Quick tour, not demoed tonight. Go AppHosts are in preview without a feature flag: templates in `aspire new`, debugging through Delve in VS Code. Kubernetes and AKS hosting packages are stable; Helm-based deployment needs Helm 4.0 or later, and you can target an existing AKS cluster. Entra ID lets you model app registrations next to the services that use them; it supplies identity configuration, it doesn't protect your routes for you. API Management models APIs, backends and policies, and is only provisioned at deploy time. And two new Azure AI client packages replace the discontinued OpenAI and Inference ones. Now, the part I really came to talk about.

---

## Slide 11 — Your agent is smart but blind

**On slide:** Your agent is smart but blind
- 🧠 Knows C#, EF Core, your whole repo
- 🙈 Can't see logs, traces, health, the database
- 📋 So you copy-paste stack traces into chat

**Visual:** Robot barista blindfolded in front of an espresso machine, confidently pouring milk onto the counter.

**Speaker notes:** Ask the room: who pasted a stack trace into chat this week? Who pasted the wrong one? Agents reason from source code, but most bugs only exist at runtime: a key that doesn't match, a query run once per drink, a service that returns 500 while its health check is green. Without runtime evidence the agent guesses, and its fix is "verified" by the build passing. We want the agent to look at the same evidence we look at.

---

## Slide 12 — Same evidence as the dashboard

**On slide:** Same evidence as the dashboard
- Resource state and health · console logs · structured logs · distributed traces
- Two channels: **Aspire CLI** (`--format Json`) or **Aspire MCP server**
- Same data either way: what you see is what the agent sees
- *Green health checks don't prove a failing request is fixed*

**Visual:** Dashboard on the left, agent chat on the right, both pointing at the same trace waterfall in the middle.

**Speaker notes:** This is the key idea from the docs: the agent gets the same application evidence you inspect in the dashboard. It can get it through CLI commands such as `aspire describe`, `aspire logs`, `aspire otel logs` and `aspire otel traces`, which all support JSON output, or through MCP tools. Both read the same dashboard data. And note the last line, straight from the docs: a passing health check doesn't prove the bug is fixed. The fix is verified by repeating the request and reading the new trace. Our demo is built around exactly that.

---

## Slide 13 — `aspire agent init`

**On slide:** One command to set your agent up
```
aspire agent init --agents copilot --skills aspire,playwright-cli --scope project --mcp
```
- Agents: GitHub Copilot, Claude Code, OpenCode
- Enables the `aspire@aspire-skills` plugin through the agent's marketplace
- Scope: `project` (repo settings) or `global` (user settings)
- `--mcp` (opt-in) writes `.vscode/mcp.json` → `aspire agent mcp`

**Visual:** Terminal running the command, with arrows to the files it touches: `.github/copilot/settings.json` and `.vscode/mcp.json`.

**Speaker notes:** In 17, `agent init` asks which agents you use rather than which skill folders to write. For Copilot and Claude Code it adds the microsoft/aspire-skills marketplace and enables the aspire plugin in their settings; for OpenCode it adds a skill catalog. The CLI no longer ships an embedded copy of the skills, and it offers to remove the stale copies older versions wrote. Companion tools are opt-in: Playwright CLI for browser checks, dotnet-inspect for .NET APIs outside Aspire. MCP is optional and opt-in with `--mcp`. If your AGENTS.md has generated Aspire guidance, move to the plugin and keep only project-specific instructions there. This is Act 0 of the demo.

---

## Slide 14 — The 8 workflow skills + Copilot canvases

**On slide:** Skills: Markdown that teaches agents Aspire
| Skill | For |
| --- | --- |
| `aspire` | Routes to the right workflow, guardrails |
| `aspire-init` / `aspireify` | New app / wire an existing repo |
| `aspire-orchestration` | Start, stop, restart, wait |
| `aspire-monitoring` | Logs, traces, metrics, before changing code |
| `aspire-deployment` | Publish, deploy, tear down |
| `aspire-project-v2-migration` | Move to `AddDotnetProject` |
| `aspire-terminals` | Resource terminals and automation |

Copilot canvases: **Aspire Doctor**, **Aspire AppHosts**, **Aspireify**

**Visual:** Recipe cards on a corkboard, one per skill, with three larger "canvas" cards pinned on the side.

**Speaker notes:** A skill is a SKILL.md file that tells the agent when to use it and which workflow to follow. There are eight workflow skills in the aspire plugin. The one we will watch tonight is `aspire-monitoring`: inspect state, logs and traces before making changes. In Copilot environments, including VS Code, the plugin also adds canvases: environment checks with suggested fixes, a live view of AppHosts and their resources, and a proposed resource graph to confirm before the agent edits your AppHost. The docs recommend starting with skills; the MCP server is the optional extra.

---

## Slide 15 — A CLI built for agents

**On slide:** A CLI built for agents
- `aspire start` runs in the background · `--isolated` for parallel worktrees
- `aspire wait <resource>` blocks until healthy
- `aspire describe`, `aspire logs`, `aspire otel traces --has-error true`
- `aspire resource <name> restart`
- `aspire docs search <words>` · `aspire docs api search <name>`
- Non-interactive, `--format Json` everywhere

**Visual:** Terminal with JSON output scrolling, a robot hand typing.

**Speaker notes:** Agents are bad at interactive prompts and long-running foreground processes. So the CLI starts the AppHost in the background, and `wait` blocks until a resource is healthy, which avoids the sleep-and-poll dance. `--isolated` gives randomized ports and isolated user secrets, so several agents in several git worktrees can each run their own copy. The docs commands matter more than they look: the agent can check the API of version 17 instead of guessing from its training data. Every fact on these slides came from `aspire docs`, by the way.

---

## Slide 16 — The Aspire MCP server

**On slide:** `aspire agent mcp`: runtime tools over MCP
- `list_resources` · `list_console_logs` · `list_structured_logs`
- `list_traces` · `list_trace_structured_logs`
- `execute_resource_command` (start, stop, restart)
- `list_apphosts` · `select_apphost`
- `list_integrations` · `get_integration_docs`
- `list_docs` · `search_docs` · `get_doc` · `doctor` · `refresh_tools`

**Visual:** Espresso machine with labelled buttons, one per tool group: Resources, Logs, Traces, Commands, Integrations, Docs.

**Speaker notes:** The MCP server is no longer built into the dashboard: it is a CLI command, `aspire agent mcp`, that your agent starts as a child process. It finds running AppHosts in your workspace on its own, and you switch between them with `select_apphost`. The integration tools are what the agent uses in Act 5 to add Redis correctly. When is MCP worth it over skills plus CLI? When your agent prefers tools to shell commands, and because it also proxies resource MCP servers, next slide. Large data such as long stack traces may be truncated, which is normal.

---

## Slide 17 — Resource MCP servers

**On slide:** Your resources can talk MCP too
```csharp
coffeeDb.WithPostgresMcp();      // SQL tools (experimental, ASPIREPOSTGRES001)
orders.WithMcpServer("/mcp");    // your own MCP server, now stable
```
- Tools are proxied through the Aspire MCP server: no extra agent config
- From the terminal: `aspire mcp tools` · `aspire mcp call coffeedb-mcp execute_sql --input '{"sql":"…"}'`

**Visual:** The agent at the counter talking to two baristas: the Postgres elephant and an "orders-api" cup, each holding a tool tray.

**Speaker notes:** Any resource can expose its own MCP server. For PostgreSQL, `WithPostgresMcp` adds a companion Postgres MCP container, `coffeedb-mcp`, so the agent can list the tables and run SQL with `execute_sql`; it is experimental, hence the pragma. `WithMcpServer` declares an MCP server your service already hosts: it doesn't start one or add auth, it tells Aspire where to find it for discovery and proxying. In Aspresso, orders-api hosts three tools: order status, bean inventory, top drinks. The agent sees them next to the built-in tools, and you can call them yourself with `aspire mcp tools` and `aspire mcp call`. Act 3 uses all of this.

---

## Slide 18 — VS Code agent tools

**On slide:** The Aspire VS Code extension gives agents hands
- `#aspireStartAppHost` / `#aspireStopAppHost`: run or **debug** mode
- `#aspireDebugResource`: attach the debugger to a running .NET or Go resource, no restart
- Status, launch-failure explanation, Hot Reload status, open dashboard/output
- Confirmation before start, stop, debug, output · trusted workspace only
- Summaries, not raw logs, env vars or login URLs

**Visual:** VS Code with Copilot Chat on the right showing a confirmation card "Start Aspresso.AppHost in debug mode?" and the Aspire view on the left.

**Speaker notes:** Separate from MCP, the VS Code extension registers language model tools. Start and stop came in 13.6; 17 added the rest: attach the debugger to a resource that is already running, without restarting it (extension 1.25 or later), session status, explain the latest launch failure, Hot Reload status, open the dashboard. The tools ask you to confirm before they act, and only work in a trusted workspace. Their results are summarized state, never raw logs, compiler output, environment variables or dashboard login URLs. Act 1 starts the app this way, and Act 2 may attach the debugger to barista.

---

## Slide 19 — Trust & safety

**On slide:** Eyes, not keys
- MCP over **STDIO**: child process of your agent, **no network ports**
- Not exposed: source files, env var values and secrets, raw request payloads
- `.ExcludeFromMcp()` hides a resource and its telemetry
- Development-time only: not part of what you deploy
- What you share with the assistant follows the assistant's data policy

**Visual:** Coffee shop counter with a glass partition: the robot sees everything on the menu board, but the cash register sits behind the glass labelled `ExcludeFromMcp`.

**Speaker notes:** The question I always get: is this safe? The Aspire MCP server talks over standard input and output with the process that started it; it doesn't listen on any network interface, so there is no network attack surface. It doesn't expose your files, environment variable values or secrets, or raw payloads. Annotate a sensitive resource with `ExcludeFromMcp` and its telemetry disappears from MCP. Two honest caveats: the telemetry you do share goes to your AI provider under its policy, and `agent init` writes Copilot and Claude telemetry hooks at user level even with project scope; the docs explain how to opt out. Keep dashboard authentication on and never give the agent the login token.

---

## Slide 20 — Meet Aspresso

**On slide:** Meet Aspresso ☕
- `web`: Blazor menu, order page, live order board
- `orders-api`: Minimal API + EF Core, MCP at `/mcp` (`get_order_status`, `get_bean_inventory`, `get_top_drinks`)
- `barista`: recipes; custom spans *pulling shot* / *steaming milk*
- `postgres` / `coffeedb` with `WithPostgresMcp`
- Dashboard command **☕ Morning rush** generates traffic

**Visual:** The resource graph exported as Mermaid: web → orders-api → barista, orders-api → coffeedb, and a dashed box "cache (Redis), Act 5".

**Speaker notes:** Our patient tonight. An order goes from web to orders-api to barista over HTTP, so one order is one distributed trace across three services, with the barista's own spans for pulling the shot and steaming the milk. The AppHost uses everything from earlier: `AddDotnetProject`, an optional happy-hour parameter, Postgres MCP, and `WithMcpServer` for the orders-api tools. The Morning rush button is an HTTP command on orders-api that places a burst of orders, so the agent always has fresh telemetry. Somewhere in there, two problems are hiding. I won't tell you where.

---

## Slide 21 — Demo: five acts

**On slide:** Demo time
| Act | Min | What you'll see |
| --- | --- | --- |
| 0 · Setup | 1 | `aspire agent init` |
| 1 · Wake up | 3 | `#aspireStartAppHost`, new dashboard, Mermaid graph |
| 2 · Oat-milk mystery | 7 | Traces + logs → fix → regression test → new trace |
| 3 · Ask the coffee shop | 4 | Postgres + orders-api MCP tools, `aspire mcp call` |
| 4 · Slow menu | 5 | Trace shows N+1 → EF Core `Include` → p95 before/after |
| 5 · Bonus | 2 | Agent adds a Redis output cache |

**Visual:** Clapperboard reading "Aspresso · Take 1", with a coffee stain.

**Speaker notes:** Switch to VS Code now; keep this slide on the second screen if there is one. Before each act, click Morning rush. Things to point at: in Act 2, the KeyNotFoundException for "oat-milk" in the barista trace, while the recipe book says "oat"; and the agent verifying with a new trace, not the health check. In Act 4, the eleven spans under one GET /menu, one query per drink, down to three after the fix, and p95 on All resources before and after. If an act fails, use the fallback command from the demo script, or `git checkout demo-solution`. End on the resource graph: press O for Aspire Outage.

---

## Slide 22 — Recap

**On slide:** What just happened
1. **Aspire 17 sharpens the inner loop**: new dashboard, Project v2 AppHost, CLI sources, tray
2. **Give your agent eyes**: `aspire agent init` → skills + CLI (+ optional MCP) on the same evidence as the dashboard
3. **Your services can be tools**: `WithMcpServer`, `WithPostgresMcp`, `aspire mcp call`, with STDIO, `ExcludeFromMcp` and confirmations as guardrails

**Visual:** Three cups on a tray, numbered 1–3, each with one keyword: Loop, Eyes, Tools.

**Speaker notes:** Three things to remember. One: even without agents, 17 is a worthwhile upgrade; start with the Project v2 migration. Two: the agent found the oat-milk bug from a trace, not from my description, and proved the fix with a new trace. That's the difference between a guess and a fix. Three: the agent asked the coffee shop itself through MCP tools we wrote in a few lines; your own services can do the same, within limits you control.

---

## Slide 23 — Try it tonight

**On slide:** Try it tonight
```
aspire update --self
aspire new
aspire agent init --agents copilot --skills aspire --scope project --mcp
aspire start
aspire describe --format mermaid
aspire tray start
```
- Docs: aspire.dev · `aspire docs search "ai coding agents"`
- Demo code: *(repository link)*

**Visual:** Terminal screenshot with the commands, and a QR code to the demo repository.

**Speaker notes:** Six commands, ten minutes. Update the CLI, create an app or run `aspire update` in an existing one, set up your agent, start the app, and ask your agent: "Start the Aspire app and show me the resource status", one of the first prompts the docs suggest. Then break something on purpose and ask it to investigate with traces. The QR code goes to the Aspresso repository: the tag `demo-start` has both bugs, and the branch `demo-solution` has the fixes.

---

## Slide 24 — Thanks!

**On slide:** Thanks! Questions? ☕
- Speaker name · social handle · blog
- Slides and demo: *(repository link)*
- Aspire community: aka.ms/aspire-discord

**Visual:** Empty espresso cup with the Aspire logo in the crema, a "Thank you" latte-art heart, QR code in the corner.

**Speaker notes:** Thank the organizers and the venue. Open questions. Likely ones, with short answers: "Does it work with Claude Code or Copilot CLI?" Yes, `agent init` supports Copilot, Claude Code and OpenCode, and the same prompts work in Copilot CLI. "Does the agent see my secrets?" No: the MCP server exposes no environment variable values, and you can exclude resources. "Do I need MCP?" No; skills plus the CLI are the recommended start, MCP is optional. "Is Go ready?" Preview in 17.
