# ☕ Aspresso

A small coffee shop, orchestrated by Aspire 17, for the talk **"Espresso-Driven Development: Aspire 17 + AI Coding Agents"**.
An AI coding agent finds and fixes two bugs live, using only what Aspire shows it: resources, logs, traces and database queries.

```mermaid
flowchart LR
  web["web<br/>Blazor menu + order board"] --> orders["orders-api<br/>Minimal API + EF Core<br/>MCP server at /mcp"]
  orders --> barista["barista<br/>recipes, brewing spans"]
  orders --> db[("coffeedb<br/>PostgreSQL + Postgres MCP")]
```

| Resource | What it does |
| --- | --- |
| `web` | Menu cards, milk picker, order button and a live order board (refreshes every 2 s). |
| `orders-api` | `GET /menu`, `POST /orders`, `GET /orders/{id}`, `GET /orders/board`, `POST /admin/morning-rush`; MCP tools `get_order_status`, `get_bean_inventory`, `get_top_drinks`. |
| `barista` | `POST /brew`: checks the recipe and adds "pulling shot" / "steaming milk" spans. |
| `postgres` / `coffeedb` | The menu, milks, beans and orders, in snake_case tables (`drinks`, `milk_options`, `orders`, …). `WithPostgresMcp` lets the agent run SQL. |

The dashboard has a **☕ Morning rush** command on `orders-api`: twelve customers order, some with oat milk. Click it before each act so the agent has fresh telemetry.
The optional parameter `happy-hour-discount` (for example `0.2`) lowers every price.

## Prerequisites

- .NET 11 SDK (11.0.100 or later; `global.json` pins it and opts in to Microsoft.Testing.Platform)
- Aspire CLI 17 (`aspire --version`)
- Docker, running
- For the demo: VS Code with GitHub Copilot (agent mode) and the Aspire extension v1.25.0 or later; Copilot CLI works as a backup

## Run it

```pwsh
aspire start                      # builds and starts the AppHost in the background
aspire wait web                   # waits until web (and what it waits for) is healthy
aspire describe --format Mermaid  # the resource graph
aspire stop
```

`dotnet test --solution Aspresso.slnx` starts the whole app with `Aspire.Hosting.Testing` (Docker needed) and checks that a whole-milk latte is ready.

## The demo branches

| Ref | State |
| --- | --- |
| tag `demo-start` | Where the talk starts: oat-milk drinks are spilled and the menu runs one query per drink. |
| branch `demo-solution` | Both fixes, the oat-milk regression test and a Redis output cache for the menu. Use it to skip an act that fails on stage. |

The two planted problems carry a `// DEMO: act N` comment on `demo-start`. The talk material (`talk/`) and the plan (`.alta/`) describe the bugs, so `.vscode/settings.json` hides them from the agent's workspace search.

## Reset the demo

```pwsh
aspire stop
git checkout --force demo-start   # drops the agent's edits
git clean -fd src tests           # removes files the agent added
```

The orders stay in the Postgres data volume between runs. For a fresh database (stock back to full, no orders), also run `aspire stop --force --volumes`.

## The talk

- [talk/abstract.md](talk/abstract.md): title, abstract, takeaways
- [talk/slides.md](talk/slides.md): about 24 slides with speaker notes
- [talk/demo-script.md](talk/demo-script.md): pre-flight checklist and the five acts, minute by minute
