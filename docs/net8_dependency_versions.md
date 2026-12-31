# Hiding `net8.0` dependency versions from Dependabot

Some packages are pinned to older versions for `net8.0` builds only. Those versions live in [`Net8DependencyVersions.props`](../Net8DependencyVersions.props), and they are written so Dependabot cannot update them. This document explains why, how it works, and what it depends on.

## Why

The library targets both `net8.0` and `net10.0` (see the .NET 8 policy in the [README](../README.md)). The newest major versions of some packages, such as `Microsoft.Extensions.Http` 11.x and `Microsoft.SourceLink.GitHub` 11.x, do not support `net8.0`. Each project therefore uses the latest version by default and overrides it for `net8.0`:

```xml
<PackageReference Include="Microsoft.Extensions.Http" Version="11.0.0" />
<PackageReference Update="Microsoft.Extensions.Http" Version="$(Net8MicrosoftExtensionsHttpVersion)" Condition="'$(TargetFramework)' == 'net8.0'" />
```

Dependabot does not understand this split. It sees an outdated version and proposes the newest one for the `net8.0` line too, as it did in [#393](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/393).

Dependabot `ignore` rules cannot fix this. They match on package name only, so ignoring the `net8.0` line would also block updates to the `net10.0` line, which uses the same package name.

Spectre.Console 0.58.0 falls back to its .NET Standard 2.0 build on `net8.0`, bringing in `Microsoft.Bcl.AsyncInterfaces` and `Microsoft.Bcl.TimeProvider` 11.x, which emit unsupported-framework warnings. Keep `Spectre.Console`, `Spectre.Console.Json`, `Spectre.Console.Testing`, and `Spectre.Console.Cli` on the same `Net8SpectreConsoleVersion` pin (0.57.2), because the companion packages require at least their own version of `Spectre.Console`.

## How it works

There are two parts. The first stops Dependabot from proposing these updates. The second makes sure an incompatible version fails the build if it gets in anyway.

### 1. Hide the versions from Dependabot

Dependabot's NuGet updater (`XmlFileWriter` in [dependabot-core](https://github.com/dependabot/dependabot-core/blob/main/nuget/helpers/lib/NuGetUpdater/NuGetUpdater.Core/Updater/FileWriters/XmlFileWriter.cs)) handles a `Version` value like this:

1. If the value parses as a NuGet version or version range, it replaces the value.
2. Otherwise, if the value contains a simple property reference matching `\$\((?<PropertyName>[A-Za-z0-9_]+)\)`, it finds the `<PropertyName>` definition in a `<PropertyGroup>` and repeats step 1 on that property's value.
3. Otherwise, it logs `Unable to find appropriate location to update package ...` and leaves the file unchanged.

That is why a plain property such as `<Net8MicrosoftExtensionsHttpVersion>10.0.15</Net8MicrosoftExtensionsHttpVersion>` would not help: Dependabot follows the reference and updates the property.

Instead, each property value is wrapped in an MSBuild property function:

```xml
<Net8MicrosoftExtensionsHttpVersion>$([System.String]::Copy('10.0.15'))</Net8MicrosoftExtensionsHttpVersion>
```

MSBuild evaluates this to `10.0.15`. Dependabot reaches step 3, because the text is not a version and `$([` does not match its property-reference pattern. The version still appears as plain text in the file, so people can read and update it.

The projects that pin `net8.0` versions import the file explicitly:

```xml
<Import Project="../Net8DependencyVersions.props" />
```

### 2. Fail the build when an incompatible version gets in

Packages that do not support a target framework ship a `buildTransitive/*.targets` file. That file raises a warning like this:

```
Microsoft.Extensions.Http 11.0.1 doesn't support net8.0 and has not been tested with it.
```

The `<Warning>` task in that file has no warning code. `TreatWarningsAsErrors` only covers compiler and NuGet warnings, so these warnings never failed the build. That is how [#393](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/393) passed CI with hundreds of them.

Every project now also sets:

```xml
<MSBuildTreatWarningsAsErrors>true</MSBuildTreatWarningsAsErrors>
```

This turns all MSBuild warnings, including these, into errors. If Dependabot ever starts updating the hidden versions, or someone bumps them by hand to an unsupported version, the `net8.0` CI jobs fail instead of passing quietly.

## Assumptions

This setup relies on the following. If any of them stop being true, revisit this approach.

- **Dependabot's NuGet updater only rewrites literal versions and simple `$(Name)` property references.** This is current behavior, not a documented contract. If Dependabot learns to evaluate property functions, it may start proposing updates to these versions again. `MSBuildTreatWarningsAsErrors` then fails those PRs, and they should be closed.
- **An unchangeable version does not fail the whole Dependabot run.** Today the updater logs a warning and moves on, so the other packages in the `nuget-dependencies` group still get updated. If a future Dependabot version treats this as a fatal error, grouped updates may stop arriving.
- **Incompatible packages warn during the build.** The safety net depends on packages shipping the `buildTransitive` "doesn't support" warning, as the `Microsoft.Extensions.*` and `System.*` packages do today. A package that drops support without that warning would not be caught.
- **Nothing sets `SuppressTfmSupportBuildWarnings`.** Setting that property silences the warnings, so the build would no longer catch incompatible versions.
- **Other MSBuild warnings are errors too.** `MSBuildTreatWarningsAsErrors` affects every MSBuild warning, not just these. A new SDK warning (for example, one that marks `net8.0` as end of life) will fail the build and must be fixed or suppressed on purpose.
- **These pins go away with `net8.0`.** When `net8.0` support is dropped, delete `Net8DependencyVersions.props`, its imports, and the `Condition="'$(TargetFramework)' == 'net8.0'"` package references.

## Updating a pinned version

Dependabot will not propose updates for these packages, so check them by hand from time to time. Edit the version inside `Copy('...')` in `Net8DependencyVersions.props`, keeping it on the newest release line that still supports `net8.0`. Then build and test both target frameworks. Do not replace the property function with a literal version, or Dependabot will start updating it again.
