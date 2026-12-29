<p align="center">
  <img src="assets/Icon.jpg" alt="TedToolkit Logo" width="180" />
</p>

<h1 align="center">TedToolkit</h1>

<p align="center">
  A collection of open-source .NET libraries focused on <strong>source generation</strong>, <strong>type safety</strong>, and <strong>zero-allocation patterns</strong>.
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="License: MIT" /></a>
</p>

---

## Libraries

### Core & Runtime Utilities

- **[TedToolkit.Raii](https://github.com/TedToolkit/TedToolkit.Raii)** — Minimal, thread-safe, Native AOT-compatible synchronous and asynchronous RAII guard base classes and weak-reference lifecycle tracking for modern .NET.
- **[TedToolkit.Refly](https://github.com/TedToolkit/TedToolkit.Refly)** — Disposable and async-disposable `StrongBox<T>` wrappers (`DisposableStrongBox<T>` and `AsyncDisposableStrongBox<T>`) for mutable structs in .NET.
- **[TedToolkit.Scopes](https://github.com/TedToolkit/TedToolkit.Scopes)** — Lightweight, high-performance sync and async ambient context scopes (`Scope<T>`, `FastScope<T>`, `ValueScope<T>`) for .NET with bundled Roslyn analyzers.
- **[TedToolkit.FileSystem](https://github.com/TedToolkit/TedToolkit.FileSystem)** — Strongly typed, normalized file system path value objects (`FilePath`, `DirectoryPath`, `FileName`) with direct BCL I/O forwarding and Git work-tree path source generation.
- **[TedToolkit.InterpolatedParser](https://github.com/TedToolkit/TedToolkit.InterpolatedParser)** — Parse strings in .NET using C# interpolated string syntax with `ref struct` handlers and regex support.

### Contracts, Validation & Localization

- **[TedToolkit.Annotations](https://github.com/TedToolkit/TedToolkit.Annotations)** — Focused .NET source-level contract annotations (assertions, boxing, const, documentation, lifetime, maintenance) with bundled Roslyn analyzers and code fixes.
- **[TedToolkit.Assertions](https://github.com/TedToolkit/TedToolkit.Assertions)** — Fluent, extensible .NET assertion library with source-generated APIs, multi-level severity (`Must` / `Should` / `Could`), assertion scopes, and localization.
- **[TedToolkit.Localizations](https://github.com/TedToolkit/TedToolkit.Localizations)** — Compile-time JSON localization framework for .NET powered by a Roslyn incremental source generator.
- **[TedToolkit.Specifications](https://github.com/TedToolkit/TedToolkit.Specifications)** — Composable .NET business specifications with C# 14 typed member selections, in-memory evaluation, and parameterized SQLite/PostgreSQL translation.

### Application Architecture & Code Generation

- **[TedToolkit.DependencyInjection](https://github.com/TedToolkit/TedToolkit.DependencyInjection)** — Compile-time service registration and modular dependency wiring for `Microsoft.Extensions.DependencyInjection` via Roslyn source generation.
- **[TedToolkit.Orchestration](https://github.com/TedToolkit/TedToolkit.Orchestration)** — Strongly typed, compile-time pipeline dependency graph and enum-based state machine source generators for .NET.
- **[TedToolkit.RoslynHelper](https://github.com/TedToolkit/TedToolkit.RoslynHelper)** — Fluent C# source code builder for Roslyn incremental source generators and analyzers.
- **[TedToolkit.CppBindings](https://github.com/TedToolkit/TedToolkit.CppBindings)** — Provider-neutral .NET C++ binding generator and runtime platform with OCCT, CGAL, Manifold, FCL, and SMLib providers.

### Mathematics, Quantities & CAD / Geometry

- **[TedToolkit.Mathematics](https://github.com/TedToolkit/TedToolkit.Mathematics)** — Small, strongly typed .NET mathematics libraries for intervals, interval sets, and asymptotic expressions.
- **[TedToolkit.Quantities](https://github.com/TedToolkit/TedToolkit.Quantities)** — Type-safe, source-generated physical quantities and units library for .NET backed by the [QUDT](https://qudt.org/) ontology.
- **[TedToolkit.Geometry](https://github.com/TedToolkit/TedToolkit.Geometry)** — Pure C# double-precision CAD geometry library for .NET covering B-reps, curves and surfaces, STEP exchange, CAD operations, tessellation, and sketches.
- **[TedToolkit.Step21](https://github.com/TedToolkit/TedToolkit.Step21)** — Schema-neutral ISO 10303-21 (STEP Part 21) reader, editor, validator, and writer for .NET with compile-time EXPRESS schema generation.

### UI, CI, Tooling & Build Infrastructure

- **[TedToolkit.Hexa.Raii](https://github.com/TedToolkit/TedToolkit.Hexa.Raii)** — Zero-allocation `readonly ref struct` RAII scope wrappers for Hexa.NET ImGui, ImPlot, ImPlot3D, and ImNodes.
- **[TedToolkit.CiContext](https://github.com/TedToolkit/TedToolkit.CiContext)** — Strongly typed, live access to CI/CD environment variables for .NET (GitHub Actions and GitLab CI/CD).
- **[TedToolkit.Build.Sdk](TedToolkit.Build.Sdk/README.md)**, **TedToolkit.CodeAnalysis**, & **TedToolkit.ModularPipelines** — Shared MSBuild SDK, bundled Roslyn analyzers (Roslynator, StyleCop, SonarAnalyzer), and ModularPipelines automation modules hosted in this repository.
- **[DevAgents](https://github.com/TedToolkit/DevAgents)** — Autonomous software engineering and repository management with AI agents.
- **[skills](https://github.com/TedToolkit/skills)** — Agent Skills marketplace of reusable TedToolkit plugins and workflows for .NET development, project governance, documentation, and tutorials.

---

## Compatibility

All libraries target a wide range of frameworks:

| Frameworks | Versions |
|---|---|
| .NET | 6.0, 7.0, 8.0, 9.0, 10.0, 11.0 |
| .NET Framework | 4.7.2, 4.8 |
| .NET Standard | 2.0, 2.1 |

> **Note:** `TedToolkit.RoslynHelper` targets `netstandard2.0` only (Roslyn analyzer requirement). `TedToolkit.Hexa.Raii.*` does not target .NET Framework 4.x.

## Shared build workflow

The [TedToolkit Build SDK](TedToolkit.Build.Sdk/README.md) provides the MSBuild configuration for local and CI builds. Its guide covers pinning an SDK version and serving new versions from GitHub tags.

Call the reusable workflow from a downstream repository's GitHub Actions workflow. Pin `uses` to a TedToolkit revision that contains `build.cs`.

```yaml
on: [push, workflow_dispatch]

jobs:
  build:
    uses: TedToolkit/TedToolkit/.github/workflows/build.yml@<commit-sha>
    with:
      solution: TedToolkit.Results.slnx
      test-projects: |
        tests/TedToolkit.Results.Tests/TedToolkit.Results.Tests.csproj
```

Project paths are relative to the calling repository's root. The following optional workflow inputs take precedence over the corresponding GitHub Actions variables when nonempty. Existing callers can omit inputs and continue using repository variables.

| Input | Repository variable | Value |
| --- | --- | --- |
| `solution` | `BUILD_SOLUTION` | Solution to build. Required for downstream repositories using the script. |
| `test-projects` | `BUILD_TEST_PROJECTS` | Optional executable test project paths, one `.csproj` per line. |
| `pack-projects` | `BUILD_PACK_PROJECTS` | Optional package project or solution paths, one per line. Required for downstream repositories publishing NuGet packages. |
| `generator-project` | `BUILD_GENERATOR_PROJECT` | Optional executable .NET project for generating sources. Runs in its own step on each runner that uses the generated files. |

`BUILD_TEST_FRAMEWORK` remains an optional repository variable for test projects with multiple target frameworks. `BUILD_CONFIGURATION` defaults to `Release`.

The workflow runs build, test, and pack as separate jobs. Test and pack build the solution on their own runners so solution-level dependencies such as analyzers are available. Test uploads TRX files as `test-results`. Pack uploads the original `.nupkg` files as `nuget-packages`.

When migrating an existing build entry point, configure solution, test and package paths through inputs or repository variables, and use `generator-project` for a source generation project when applicable. Then remove the old build project and its solution entry.

For publishing, use the shared `publish-nuget` action at the same revision. Forward the repository variables with `vars: ${{ toJSON(vars) }}` (any `BUILD_*` environment variable set on the job or step takes precedence over `vars`). Its pack step writes packages to `output/nuget/` and its publish step reads those files. The version step passes the release version to the pack and GitHub release steps. Pass the Trusted Publishing account through `nuget-user` or pass the existing secret to the action as `NUGET_API_KEY`.

```yaml
publish:
  if: github.ref == 'refs/heads/main'
  runs-on: ubuntu-latest
  permissions:
    contents: write
    id-token: write
  steps:
    - uses: TedToolkit/TedToolkit/.github/actions/publish-nuget@<commit-sha>
      with:
        nuget-user: ArchiTed
        vars: ${{ toJSON(vars) }}
```

For a local run, use the .NET 10 SDK and run `dotnet run -c Release --file /path/to/TedToolkit/build.cs` from the target repository root. Set `BUILD_STAGE` to `build`, `test`, or `pack`, along with the variables for that stage.

## License

All TedToolkit libraries are licensed under the [MIT License](LICENSE).

## Contact

[Discord](https://discord.gg/CVuD7K9T5M) | [QQ](https://qm.qq.com/q/ULXKP1cmeO)
