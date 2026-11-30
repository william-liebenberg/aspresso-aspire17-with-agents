# Demo script: Aspresso, five acts (22 min)

The agent on stage is **GitHub Copilot in VS Code, agent mode**, with the Aspire plugin (skills) and the Aspire VS Code extension. Copilot CLI accepts the same prompts as a backup.

Each act lists the prompt to paste, the path the agent is expected to take, what to point at, a fallback, and a time budget. Before each act from Act 2 on, click **☕ Morning rush** on `orders-api` in the dashboard (or run `aspire resource orders-api morning-rush`), so the agent has fresh telemetry.

> [!WARNING]
> `talk/` and `.alta/` describe the bugs. `.vscode/settings.json` hides them from the workspace search, but in rehearsal check that the agent never opens these files. If it does, open a copy of the repository without them on stage.

## Pre-flight (the day before and 15 minutes before)

The day before:

- [ ] `dotnet --list-sdks` shows 11.0.100 or later; `aspire --version` shows 17.0.0 or later.
- [ ] VS Code, GitHub Copilot and the Aspire extension **v1.25.0 or later** (needed to attach the debugger) are installed. Copilot CLI is installed as a backup.
- [ ] Rehearse Act 0 once, so the `aspire-skills` marketplace and the Playwright CLI are downloaded, then reset (below).
- [ ] `aspire start`, `aspire wait web`, `aspire stop`: this pulls the Postgres and Postgres MCP images and restores every package. Run `dotnet test --solution Aspresso.slnx` once.
- [ ] `git checkout demo-solution`, `aspire start`, `aspire stop`: this pulls the Redis image for Act 5. Then `git checkout demo-start`.
- [ ] Phone hotspot ready: the model needs network access even if the venue Wi-Fi fails.

15 minutes before:

- [ ] Docker Desktop is running; `aspire doctor` is green.
- [ ] Reset the demo (below) and start from a clean `demo-start`.
- [ ] Open the folder in VS Code and **trust the workspace** (the extension's agent tools only work in a trusted workspace).
- [ ] Copilot Chat in **agent mode**, the Aspire tools enabled in the tools picker, a model chosen and tested with one throwaway prompt.
- [ ] Editor and chat font size up (`Ctrl` + `=` twice), terminal font 18+, a light theme for the projector.
- [ ] Windows notifications off (Focus assist), Teams/Slack/Outlook closed.
- [ ] `aspire tray start` so the tray shows the AppHost during the talk.
- [ ] Browser tabs ready: the dashboard (opened from the `aspire start` output) and the web app (`https://localhost:7011`).

## Reset the demo

```pwsh
aspire stop
git checkout --force demo-start
git clean -fd src tests            # files the agent added
git status --short --ignored       # remove what Act 0 wrote if you will run it again (.vscode/mcp.json, agent settings)
```

For a fresh database too (stock full, no orders): `aspire stop --force --volumes`.

---

## Act 0 · Setup (1 min)

**You type** in the VS Code integrated terminal:

```pwsh
aspire agent init --agents copilot --skills aspire,playwright-cli --scope project --mcp
```

**Expected:** it enables the `aspire` plugin from the `microsoft/aspire-skills` marketplace for Copilot, adds the Playwright CLI skill, and with `--mcp` writes `.vscode/mcp.json`, which starts `aspire agent mcp`.

**Point at:** `.vscode/mcp.json`; the MCP server shows up in Copilot's tools picker. Say: "the skills are the recommended start, MCP is the optional extra".

**Fallback:** if the marketplace is unreachable, skip ahead; Act 1 works with the VS Code extension tools alone, and acts 2 to 4 work through the CLI.

## Act 1 · Wake up (3 min)

**Prompt:**

> Use #aspireStartAppHost to start my AppHost in debug mode, then show me the resource status.

**Expected:** a confirmation card ("Start … in debug mode?"): click **Allow**. The agent then reports `barista`, `orders-api`, `web`, `postgres`, `coffeedb` and `coffeedb-mcp` as Running and Healthy (from the extension status tool, `list_resources`, or `aspire describe`).

**Point at:** the new dashboard home (resource table), then **All resources** (states, request activity, error rate, p95). Run `aspire describe --format Mermaid` in the terminal and show the graph.

**Fallback:** `aspire start`, then `aspire wait web`, then `aspire describe`.

## Act 2 · The oat-milk mystery (7 min)

**Before:** click **☕ Morning rush**. In the web app, order a Latte with **Oat milk**: "☕ Your drink was spilled". Order one with whole milk: ready. Show that every health check is still green.

**Prompt:**

> Customers say oat-milk lattes fail. Investigate with traces and logs, fix it, add a regression test, then repeat the order and show me the new trace.

**Expected path:**

1. The `aspire-monitoring` skill: errors first. `list_traces` / `aspire otel traces barista --has-error true` finds a failing `POST /orders` trace across `web → orders-api → barista`.
2. `list_structured_logs` / `aspire otel logs barista --search oat-milk`: `KeyNotFoundException: The given key 'oat-milk' was not present in the dictionary.` and, in orders-api, "Order N spilled: the barista could not brew latte with oat-milk".
3. It opens `src/Aspresso.Barista/RecipeBook.cs` and sees the recipe keyed `"oat"`. The fix: key it `"oat-milk"`, the slug the menu uses.
4. It adds `OatMilkLatteIsReady` to `tests/Aspresso.Tests/OrderTests.cs` (same shape as `WholeMilkLatteIsReady`).
5. It applies the change with the **Rebuild** command (`aspire resource barista rebuild`; **Restart** does not recompile), repeats the oat-milk order, and shows a new trace without errors.

**Point at:** the red trace with the three services, the exception in the barista span; then the new green trace. Say: "it proved the fix with a new trace, not with the health check".

**Optional beat (if ahead of time):** "Attach the debugger to barista" (`#aspireDebugResource`, no restart), with a breakpoint in `RecipeBook.GetMilk`, then order again.

**Fallback:**

```pwsh
git checkout demo-solution -- src/Aspresso.Barista/RecipeBook.cs tests/Aspresso.Tests/OrderTests.cs
aspire resource barista rebuild
```

## Act 3 · Ask the coffee shop (4 min)

**Before:** click **☕ Morning rush**.

**Prompt:**

> How much oat milk is left, and what are today's top 3 drinks?

**Expected:** two resource MCP servers, proxied by the Aspire MCP server:

- Postgres MCP (`coffeedb-mcp`): `list_objects` to see the tables, then `execute_sql` with something like `SELECT name, stock_ml FROM milk_options WHERE slug = 'oat-milk'`.
- orders-api's own MCP server: `get_top_drinks` (and maybe `get_bean_inventory`).

**Point at:** the agent picked the database tool for stock and *our* tool for business data. Then show the same calls by hand in the terminal:

```pwsh
aspire mcp tools
aspire mcp call coffeedb-mcp execute_sql --input '{"sql":"SELECT name, stock_ml FROM milk_options"}'
aspire mcp call orders-api get_top_drinks --input '{"count":3}'
```

**Fallback:** the three commands above.

## Act 4 · The slow menu (5 min)

**Before:** click **☕ Morning rush**, then reload the web app two or three times (each load calls `GET /menu`).

**Prompt:**

> The menu page feels slow. Analyze HTTP request performance for orders-api and fix the cause.

**Expected path:** traces for `orders-api: GET /menu` show 11 spans: one query for the drinks, then **one query per drink** for its ingredients (N+1), then the milks. The agent opens `src/Aspresso.OrdersApi/MenuService.cs`, replaces the loop with `.Include(d => d.Ingredients)`, rebuilds `orders-api` (`aspire resource orders-api rebuild`), reloads the menu and compares: 3 spans instead of 11.

**Point at:** the staircase of database spans in the trace waterfall, before and after; p95 for orders-api on **All resources**. On a laptop with a local database the time saved is tens of milliseconds: the evidence is the span count, which grows with the menu.

**Fallback:**

```pwsh
git checkout demo-solution -- src/Aspresso.OrdersApi/MenuService.cs
aspire resource orders-api rebuild
```

## Act 5 · Bonus, if time (2 min)

**Prompt:**

> Add a Redis output cache for the menu.

**Expected:** the agent calls `list_integrations` and `get_integration_docs` (or `aspire docs search redis output caching`), then:

- AppHost: `Aspire.Hosting.Redis`, `var cache = builder.AddRedis("cache");`, and `orders-api` gets `.WithReference(cache).WaitFor(cache)`.
- orders-api: `Aspire.StackExchange.Redis.OutputCaching`, `builder.AddRedisOutputCache("cache")`, `app.UseOutputCache()`, and `.CacheOutput()` on `GET /menu`.

The AppHost changed, so the app restarts; `cache` appears in the resource graph.

**Fallback:** `aspire stop`, `git checkout --force demo-solution`, `aspire start`.

## Closer (30 s)

Open the resource graph in the dashboard and press **O**: *Aspire Outage*. Shoot a resource, then back to the slides for the recap.

---

## Time budget

| Act | Budget | Ends at (demo clock) |
| --- | --- | --- |
| 0 · Setup | 1 min | 1:00 |
| 1 · Wake up | 3 min | 4:00 |
| 2 · Oat-milk mystery | 7 min | 11:00 |
| 3 · Ask the coffee shop | 4 min | 15:00 |
| 4 · Slow menu | 5 min | 20:00 |
| 5 · Bonus + closer | 2 min | 22:00 |

If Act 2 runs past 13:00, skip Act 5. If Act 4 runs past 21:00, use its fallback.

## Rehearsal log

Record each rehearsal: the prompt that worked, any change to it, and the time taken.

| Date | Agent / model | Act | Time | Result | Prompt changes |
| --- | --- | --- | --- | --- | --- |
| | | | | | |
