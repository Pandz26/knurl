# spokelab - home of the Knurl tools

A personal collection of small, self-contained web tools that share one
visual identity ("Knurl") and one .NET solution. Each tool is a standalone
Blazor WebAssembly app - no server, no database, no auth - published as
static files and installable as an offline-capable PWA. They all pull their
look from the same design tokens.

## Apps

| App | What it does | Status |
|---|---|---|
| [Spoke Tension](./docs/spoke-tension.md) | Bicycle wheel spoke-tension calculator. Simple mode (the default) balances each side of a wheel and gives plain-English, per-spoke instructions; Advanced options add per-side target tensions, hub/rim geometry, turn estimates and detailed stats (see [`docs/wheel-theory.md`](./docs/wheel-theory.md)) | Working - calculator UI in place, offline-capable PWA |

## Brand

The Knurl identity - colour palette, type scale, spacing, logo - lives in
[`brand/`](./brand). `brand/tokens.json` is the single source of truth for
every colour/spacing/type value used anywhere in this repo; see
[`brand/BRAND.md`](./brand/BRAND.md) for usage rules.

## Repo layout

```
brand/                              Design tokens, brand guide, logo/favicon SVGs
docs/                                Per-app documentation
src/Knurl.SpokeTension.Core/         Plain class library: conversion maths and domain model, no UI refs
src/Knurl.SpokeTension/              Blazor WASM app (standalone, offline-capable PWA)
src/Knurl.Design/                    Razor class library: token stylesheet, layout shell, shared UI primitives
tests/Knurl.SpokeTension.Core.Tests/ xUnit tests for the Core library
.github/workflows/                   CI (test on push/PR) and CD (publish to GitHub Pages on merge to main)
```

## Running an app

```
dotnet run --project src/Knurl.SpokeTension
```

## Build / test

```
dotnet build Knurl.sln -c Release   # warnings are errors in Release
dotnet test Knurl.sln
```

## Deployment

Pushes to `main` publish `Knurl.SpokeTension` to GitHub Pages
(`.github/workflows/deploy-pages.yml`), rewriting the app's base path for
the `/<repo>/` project-subpath GitHub Pages serves from. Requires the
repo's Pages source to be set to "GitHub Actions" in repo settings.

## Conventions

See [`CLAUDE.md`](./CLAUDE.md) for C# conventions and
[`.editorconfig`](./.editorconfig) for code style.

## License

MIT - see [`LICENSE`](./LICENSE).
