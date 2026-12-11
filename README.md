# Portfolio

Personal portfolio built with Avalonia and published as a static WebAssembly site to
[lheintzmann1.github.io/portfolio](https://lheintzmann1.github.io/portfolio/).

## Projects

- `Portfolio/`: shared Avalonia UI, content models, and embedded JSON data.
- `Portfolio.Browser/`: WebAssembly entry point and static web assets used by GitHub Pages.
- `Portfolio.Desktop/`: desktop entry point for local native runs.

## Prerequisites

- .NET 10 SDK
- The `wasm-tools` workload to build the browser project

Install the workload once with `dotnet workload install wasm-tools`.

## Develop

Run the browser version with `dotnet run --project Portfolio.Browser/Portfolio.Browser.csproj`,
or the desktop version with `dotnet run --project Portfolio.Desktop/Portfolio.Desktop.csproj`.

## Publish

```bash
dotnet publish Portfolio.Browser/Portfolio.Browser.csproj -c Release -o publish
```

The static site is written to `publish/wwwroot/`. Preview it with:

```bash
python3 -m http.server --directory publish/wwwroot 5199
```

Pushing to `main` runs the same publish and deploy steps in
`.github/workflows/deploy.yml`. The workflow creates a GitHub Pages `404.html` fallback.
