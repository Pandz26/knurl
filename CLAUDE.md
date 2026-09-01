# CLAUDE.md

## Project

`spokelab` is a personal collection of small, self-contained web tools that
share one visual identity, "Knurl" (see `brand/`), and one .NET solution.
First tool: a bicycle wheel spoke-tension calculator. More tools follow the
same pattern over time.

## Stack

- .NET (current SDK: `dotnet --version` to check), C#, Blazor WebAssembly
  for each tool app.
- `src/Knurl.Shared` — Razor Class Library holding branded, reusable
  components and the compiled token stylesheet. Every tool app references it.
- `src/Tools/<ToolName>` — one Blazor WASM app per tool, all following the
  same project shape.

## Build / test / run

Once the solution exists (`Knurl.sln`):

```
dotnet build                                  # build everything
dotnet test                                   # run tests
dotnet run --project src/Tools/<ToolName>     # run a single tool app
```

Release builds treat warnings as errors (`Directory.Build.props`) — fix
warnings rather than suppressing them.

## Conventions

- File-scoped namespaces; `var` only when the type is apparent from the
  right-hand side (see `.editorconfig`).
- Nullable reference types enabled solution-wide.
- **All colour, spacing, radius, and type values must come from the shared
  token stylesheet (`src/Knurl.Shared/wwwroot/css/tokens.css`, generated from
  `brand/tokens.json`) — never hard-code a hex value, px value, or font name
  directly in a component.** If a value you need isn't in the token set, add
  it to `brand/tokens.json` first, then consume it — don't improvise inline.
- New tools go in `src/Tools/<ToolName>`, referencing `Knurl.Shared` for all
  shared UI/branding; don't duplicate branded components per-tool.
- See `brand/BRAND.md` for logo usage and colour/typography usage rules.
