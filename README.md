# spokelab — home of the Knurl tools

A personal collection of small, self-contained web tools that share one
visual identity ("Knurl") and one .NET solution. Each tool is its own app;
none of them depend on a server beyond what's needed to serve static files,
and they all pull their look from the same design tokens.

The first tool is a bicycle wheel spoke-tension calculator.

## Brand

The Knurl identity — colour palette, type scale, spacing, logo — lives in
[`brand/`](./brand). `brand/tokens.json` is the single source of truth for
every colour/spacing/type value used anywhere in this repo; see
[`brand/BRAND.md`](./brand/BRAND.md) for usage rules.

## Repo layout

```
brand/                  Design tokens, brand guide, logo/favicon SVGs
src/Knurl.Shared/       Razor Class Library — branded components + token CSS
src/Tools/<ToolName>/   One folder per tool app, each referencing Knurl.Shared
tests/                  Tests, mirroring src/
```

`src/` and the solution file are not scaffolded yet — this repo currently
holds only the brand and repo-convention layer described above. Once a tool
app exists, running it will look like:

```
dotnet run --project src/Tools/<ToolName>
```

## Conventions

See [`CLAUDE.md`](./CLAUDE.md) for build/run commands and C# conventions
once projects exist, and [`.editorconfig`](./.editorconfig) for code style.

## License

MIT — see [`LICENSE`](./LICENSE).
