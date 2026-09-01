# CLAUDE.md

## Project

`spokelab` is a personal collection of small, self-contained web tools that
share one visual identity, "Knurl" (see `brand/`), and one .NET solution.
First tool: a bicycle wheel spoke-tension calculator. More tools follow the
same pattern over time.

## Stack

- .NET 10 (`Directory.Build.props` pins `TargetFramework`), C#, Blazor
  WebAssembly (standalone) for each tool app.
- `src/Knurl.Design` — Razor Class Library holding branded, reusable
  components and the compiled token stylesheet. Every tool app references it.
- `src/<Tool>.Core` — plain class library per tool for calculation/domain
  logic, no UI references, fully unit-tested.
- `src/<Tool>` — the Blazor WASM app per tool, referencing both of the above.

## Build / test / run

```
dotnet build Knurl.sln -c Release             # build everything (warnings as errors)
dotnet test Knurl.sln                         # run tests
dotnet run --project src/<Tool>               # run a single tool app, e.g. src/Knurl.SpokeTension
```

Release builds treat warnings as errors (`Directory.Build.props`) — fix
warnings rather than suppressing them.

## Conventions

- File-scoped namespaces; `var` only when the type is apparent from the
  right-hand side (see `.editorconfig`).
- Nullable reference types enabled solution-wide.
- **All colour, spacing, radius, and type values must come from the shared
  token stylesheet (`src/Knurl.Design/wwwroot/css/tokens.css`, generated from
  `brand/tokens.json`) — never hard-code a hex value, px value, or font name
  directly in a component.** If a value you need isn't in the token set, add
  it to `brand/tokens.json` first, then consume it — don't improvise inline.
- New tools follow the `<Tool>.Core` + `<Tool>` project pair, referencing
  `Knurl.Design` for all shared UI/branding; don't duplicate branded
  components per-tool.
- See `brand/BRAND.md` for logo usage and colour/typography usage rules.
