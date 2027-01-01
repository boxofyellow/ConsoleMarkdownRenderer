# Changelog

## Upcoming Changes

### :art: Renderers :art:
- [#432](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/432): On .NET 8, narrow paragraphs, lists, table cells and code blocks no longer hang on wide characters. Only text elements too wide for an empty line are replaced with `…`.
  - ```markdown
    - :smile: 中
    ```
  - Rendered at 10 columns:
    ```text
    - …
      …
    ```
  - Before (rendering did not finish)

    <img src="{{ ** Placeholder for before ** }}" alt="No completed output for the narrow list on .NET 8" />
  - After

    <img src="{{ ** Placeholder for after ** }}" alt="Two ellipses on successive lines of the same list item at 10 columns" />

- [#429](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/429): Set `Background` and `Decoration` on a `RuleHeaderStyle` or `SpectreRuleHeaderStyle` to style the title independently of the border.
  - ```markdown
    # Overview
    ```
  - Rendered with a centered, double-line rule:
    ```text
    ═════════════ Overview ═════════════
    ```
  - Before (foreground only)

    <img src="https://github.com/user-attachments/assets/482854ed-b1ab-4054-8f27-45968030ff64" alt="White Overview title between double lines" />
  - After (blue background, bold and underline)

    <img src="https://github.com/user-attachments/assets/5ebf1123-51cf-45e7-b930-71c1fb87cb27" alt="Bold underlined Overview on blue, with the same double lines" />

- [#428](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/428): Render document-leading TOML front matter as styled text, preserving the `+++` fences without applying the metadata.
  - ```markdown
    +++
    title = "Example"
    +++
    ```
  - Rendered
    ```text
    +++
    title = "Example"
    +++
    ```
  - Before
    <img alt="TOML front matter collapsed onto one plain line with curly quotes: +++ title = “Example” +++" src="https://github.com/user-attachments/assets/5a52b131-75af-4085-9b87-12a5d4253d97" />
  - After
    <img alt="TOML front matter on three lines in dim italic, with the +++ fences kept" src="https://github.com/user-attachments/assets/63fada40-98c9-4732-9d58-c3dd422a58fe" />

- [#427](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/427): Add `UseGfmPipeTables` to opt into strict GitHub Flavored Markdown pipe-table parsing without changing the default.
  - ```markdown
    | Expression | Result |
    | --- | --- |
    | `a \| b` | Example | Extra cell |
    ```
  - Rendered

    | Expression | Result |
    | --- | --- |
    | `a \| b` | Example | Extra cell |

  - Before
    <img alt="Pipe table with an empty third header column, an Extra cell, and a literal backslash in a \| b" src="https://github.com/user-attachments/assets/0b6318d8-154e-4351-91f6-b7752b90582b" />
  - After
    <img alt="Two-column pipe table showing a | b, with the extra cell dropped" src="https://github.com/user-attachments/assets/568c7c27-96b0-4395-9ac0-336c531bea9f" />

### :wrench: Internal Improvements :wrench:
- [#396](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/396): Hide the `net8.0`-only dependency versions from Dependabot, treat MSBuild warnings (such as "doesn't support net8.0") as errors, and document the approach in [`docs/net8_dependency_versions.md`](net8_dependency_versions.md)
- [#395](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/395): Stop running CI twice for PR commits by limiting the CI `push` trigger to `main`, and run PR checks for PRs targeting any branch.

### :copilot: Agentic Workflows :copilot:
- [#423](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/423): Let Dependency Feature Scout inspect large local renderer sources with bounded searches and excerpts instead of requiring full-file GitHub reads.
- [#421](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/421): Fix Dependency Feature Scout's upstream survey by reading pinned Markdig and Spectre.Console sources through the available GitHub wrapper instead of requiring `web-fetch`.
- [#418](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/418): Tell both PR mirror agents to call the changelog finalizer with no arguments so the unsupported `depends-on` field does not prevent completion.
- [#411](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/411): Fix PR Subset Mirror's shell allowlist so the agent can `git fetch` the source PR head; the `git fetch origin:*` entry added in #409 never matched.
- [#409](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/409): Let PR Subset Mirror read changed-file lists from this repository without broadening GitHub App permissions, and stop without creating a partial mirror if the list is unavailable.
- [#406](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/406): Upgrade gh-aw from 0.92.0 to 1.4.8 and regenerate all four workflow locks. Preserve Copilot model selection, bump `actions/setup-node` to 7.2.0 and `actions/create-github-app-token` to 3.5.0, and document the additional GitHub App permissions required by the mirror workflows.
- [#403](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/403): Let `pr-code-style-mirror` and `pr-subset-mirror` create PRs that change workflow files by pushing with a GitHub App token (`allow-workflows`), report a clear `finalize_mirror_changelog` error when no mirror PR was created, and document the app setup in [`docs/agentic_workflow_github_app.md`](agentic_workflow_github_app.md)

### :writing_hand: Documentation :writing_hand:
- [#431](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/431): Document `RuleHeaderStyle` in the README, note that `WrapHeader` is ignored for it, and fix the heading style type names in the Spectre package README. Document in `docs/code-style.md` that changelog screenshots are attached to the PR and referenced by their `user-attachments` URL instead of being committed. Add descriptive `alt` text to the changelog screenshots that were missing it or used GitHub's default `alt="Image"`.
- [#414](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/414): Scope the README Build Status and API Compat badges to the `main` branch.
- [#388](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/388): Update `docs/code-style.md` with recurring review feedback: keep existing tests, `DataRow`s, and list items intact when inserting new ones.

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [Markdig](https://www.nuget.org/packages/Markdig) | `1.6.0` | `1.8.0` | [Diff](https://github.com/xoofx/markdig/compare/1.6.0...1.8.0) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) (`net10.0` only) | `11.0.0` | `11.0.1` | [Diff](https://github.com/dotnet/dotnet/compare/v11.0.0...v11.0.1) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.12.0` | `18.13.0` | [Diff](https://github.com/microsoft/vstest/compare/v18.12.0...v18.13.0) |
| [Spectre.Console](https://www.nuget.org/packages/Spectre.Console) (`net10.0` only) | `0.57.2` | `0.58.0` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.57.2...0.58.0) |
| [Spectre.Console.Cli](https://www.nuget.org/packages/Spectre.Console.Cli) (`net10.0` only) | `0.57.2` | `0.58.0` | [Diff](https://github.com/spectreconsole/spectre.console.cli/compare/0.57.2...0.58.0) |
| [Spectre.Console.Json](https://www.nuget.org/packages/Spectre.Console.Json) (`net10.0` only) | `0.57.2` | `0.58.0` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.57.2...0.58.0) |
| [Spectre.Console.Testing](https://www.nuget.org/packages/Spectre.Console.Testing) (`net10.0` only) | `0.57.2` | `0.58.0` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.57.2...0.58.0) |
| [github/codeql-action/init](https://github.com/github/codeql-action) | `v4.39.4` | `v4.39.7` | [Diff](https://github.com/github/codeql-action/compare/v4.39.4...v4.39.7) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action) | `v4.39.4` | `v4.39.7` | [Diff](https://github.com/github/codeql-action/compare/v4.39.4...v4.39.7) |
| [codecov/codecov-action](https://github.com/codecov/codecov-action) | `v7.1.1` | `v7.2.0` | [Diff](https://github.com/codecov/codecov-action/compare/v7.1.1...v7.2.0) |

- [#435](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/435): Bump `codecov/codecov-action` from v7.1.1 to v7.2.0.
- [#430](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/430): Upgrade Spectre.Console, Cli, Json, and Testing to 0.58.0 on `net10.0` to pick up narrow-terminal rendering fixes; keep `net8.0` on 0.57.2.
- [#419](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/419): Bump Markdig from 1.6.0 to 1.8.0.
- [#413](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/413): Bump `github/codeql-action/init` and `github/codeql-action/analyze` from 4.39.5 to 4.39.7.
- [#405](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/405): Bump `github/codeql-action/init` and `github/codeql-action/analyze` from 4.39.4 to 4.39.5
- [#398](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/398): Pin `Microsoft.Extensions.Http` to 11.0.1 in `ConsoleMarkdownRenderer.Example`, `ConsoleMarkdownRenderer.ExampleTests`, `ConsoleMarkdownRenderer.Fakes.Tests`, and `ConsoleMarkdownRenderer.Tests`, keeping their `net8.0` builds on the `net8.0`-compatible version
- [#397](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/397): Bump `Microsoft.Extensions.Http` and `Microsoft.NET.Test.Sdk`, keeping the `net8.0` builds of `ConsoleMarkdownRenderer.Fakes` and `ConsoleMarkdownRenderer.Spectre.Tests` on the `net8.0`-compatible `Microsoft.Extensions.Http` version

### :new: New Contributors :new:
- @dubstefu: https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/429

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.8...main

## [v0.12.8](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.8)

### :writing_hand: Documentation :writing_hand:
- [#387](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/387): Prepare the v0.12.8 release notes.

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) (`net8.0` only) | `11.0.0` | `10.0.15` | [Diff](https://github.com/dotnet/dotnet/compare/v11.0.0...v10.0.15) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) (`net8.0` only) | `11.0.100` | `10.0.404` | [Diff](https://github.com/dotnet/dotnet/compare/v11.0.100...v10.0.404) |

- [#386](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/386): Use `net8.0`-compatible dependency versions, treat build warnings as errors across all projects, and document the .NET 8 compatibility policy

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.7...v0.12.8

## [v0.12.7](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.7)

### :copilot: Agentic Workflows :copilot:
- [#363](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/363): Allow Dependency Feature Scout to invoke its restricted MCP CLI wrappers and require explicit safe outputs for skipped, empty, or blocked runs.
- [#362](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/362): Make PR subset mirrors maintain the Dependencies changelog entry and table, add a full code-style mirror workflow that preserves generated files, and finalize new mirror PR links with their assigned numbers.
- [#361](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/361): Bump gh-aw from 0.88.7 to 0.92.0

### :writing_hand: Documentation :writing_hand:
- [#385](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/385): Prep for 0.12.7 release

### :wrench: Internal Improvements :wrench:
- [#370](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/370): Run a reduced CI test matrix on non-main branches, with an option to run the full matrix on workflow dispatch.

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [actions/setup-dotnet](https://github.com/actions/setup-dotnet) | `v6.0.0` | `v6.1.0` | [Diff](https://github.com/actions/setup-dotnet/compare/v6.0.0...v6.1.0) |
| [coverlet.collector](https://www.nuget.org/packages/coverlet.collector) | `10.1.0` | `10.1.1` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.1.0...v10.1.1) |
| [coverlet.msbuild](https://www.nuget.org/packages/coverlet.msbuild) | `10.1.0` | `10.1.1` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.1.0...v10.1.1) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.38.3` | `v4.39.4` | [Diff](https://github.com/github/codeql-action/compare/v4.38.3...v4.39.4) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.38.3` | `v4.39.4` | [Diff](https://github.com/github/codeql-action/compare/v4.38.3...v4.39.4) |
| [Markdig](https://www.nuget.org/packages/Markdig) | `1.4.0` | `1.6.0` | [Diff](https://github.com/xoofx/markdig/compare/1.4.0...1.6.0) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.13` | `11.0.0` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.13...v11.0.0) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.11.0` | `18.12.0` | [Diff](https://github.com/microsoft/vstest/compare/v18.11.0...v18.12.0) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) | `10.0.402` | `11.0.100` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.402...v11.0.100) |
| [MSTest.TestAdapter](https://www.nuget.org/packages/MSTest.TestAdapter) | `4.5.1` | `4.5.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.5.1...v4.5.3) |
| [MSTest.TestFramework](https://www.nuget.org/packages/MSTest.TestFramework) | `4.5.1` | `4.5.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.5.1...v4.5.3) |

- [#384](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/384): Bump the github-actions group with 2 updates (`github/codeql-action/init` and `github/codeql-action/analyze`)
- [#382](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/382): Bump the nuget-dependencies group with 2 updates (`coverlet.collector` and `coverlet.msbuild`)
- [#380](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/380): Bump the nuget-dependencies group with 5 updates (`Microsoft.Extensions.Http`, `Microsoft.NET.Test.Sdk`, `Microsoft.SourceLink.GitHub`, `MSTest.TestAdapter`, and `MSTest.TestFramework`)
- [#379](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/379): Bump the github-actions group with 3 updates (`actions/setup-dotnet`, `github/codeql-action/init`, and `github/codeql-action/analyze`)
- [#375](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/375): Bump the nuget-dependencies group with 5 updates (`Markdig`, `Microsoft.Extensions.Http`, `Microsoft.SourceLink.GitHub`, `MSTest.TestAdapter`, and `MSTest.TestFramework`)
- [#371](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/371): Bump the github-actions group with 2 updates (`github/codeql-action/init` and `github/codeql-action/analyze`)
- [#367](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/367): Bump the nuget-dependencies group with 1 update (`Markdig`)
- [#366](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/366): Bump the github-actions group with 2 updates (`github/codeql-action/init` and `github/codeql-action/analyze`)

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.6...v0.12.7

## [v0.12.6](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.6)

### :copilot: Agentic Workflows :copilot:
- [#346](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/346): Bump gh-aw from 0.87.10 to 0.88.7
- [#335](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/335): Bump gh-aw from 0.86.2 to 0.87.10 - Set an explicit `concurrency.job-discriminator` to address warnings

### :writing_hand: Documentation :writing_hand:
- [#360](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/360): Prep for 0.12.6 release
- [#355](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/355): Add per-release dependency tables with linked starting versions, ending versions, and source comparisons
- [#350](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/350): Update code-style.md with where consumer-visible bug fixes belong in the changelog
- [#336](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/336): Fix some typos

### :wrench: Internal Improvements :wrench:
- [#343](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/343): Move UseAdvancedExtensions to the end
- [#342](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/342): Add explicit pipeline setup for the renderer

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [actions/upload-artifact](https://github.com/actions/upload-artifact) | `v7.0.1` | `v7.0.2` | [Diff](https://github.com/actions/upload-artifact/compare/v7.0.1...v7.0.2) |
| [codecov/codecov-action](https://github.com/codecov/codecov-action) | `v7.0.0` | `v7.1.1` | [Diff](https://github.com/codecov/codecov-action/compare/v7.0.0...v7.1.1) |
| [coverlet.collector](https://www.nuget.org/packages/coverlet.collector) | `10.0.1` | `10.1.0` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.0.1...v10.1.0) |
| [coverlet.msbuild](https://www.nuget.org/packages/coverlet.msbuild) | `10.0.1` | `10.1.0` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.0.1...v10.1.0) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.37.7` | `v4.38.3` | [Diff](https://github.com/github/codeql-action/compare/v4.37.7...v4.38.3) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.37.7` | `v4.38.3` | [Diff](https://github.com/github/codeql-action/compare/v4.37.7...v4.38.3) |
| [Markdig](https://www.nuget.org/packages/Markdig) | `1.3.2` | `1.4.0` | [Diff](https://github.com/xoofx/markdig/compare/1.3.2...1.4.0) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.11` | `10.0.13` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.11...v10.0.13) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.9.0` | `18.11.0` | [Diff](https://github.com/microsoft/vstest/compare/v18.9.0...v18.11.0) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) | `10.0.400` | `10.0.402` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.400...v10.0.402) |
| [MSTest.TestAdapter](https://www.nuget.org/packages/MSTest.TestAdapter) | `4.3.3` | `4.5.1` | [Diff](https://github.com/microsoft/testfx/compare/v4.3.3...v4.5.1) |
| [MSTest.TestFramework](https://www.nuget.org/packages/MSTest.TestFramework) | `4.3.3` | `4.5.1` | [Diff](https://github.com/microsoft/testfx/compare/v4.3.3...v4.5.1) |
| [Spectre.Console.Cli](https://www.nuget.org/packages/Spectre.Console.Cli) | `0.55.0` | `0.57.2` | [Diff](https://github.com/spectreconsole/spectre.console.cli/compare/0.55.0...0.57.2) |

- [#358](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/358) (non-generated workflow files only): [pr-subset-mirror] Mirror subset of #356: Bump the github-actions group
- [#357](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/357): Bump the nuget-dependencies group with 3 updates
- [#354](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/354): Bump the nuget-dependencies group with 2 updates
- [#353](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/353): Bump the nuget-dependencies group with 3 updates and fix Spectre.Console.Cli compatibility
- [#351](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/351): Bump the github-actions group with 2 updates
- [#348](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/348): Bump the nuget-dependencies group with 1 update
- [#347](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/347): Bump the github-actions group with 3 updates
- [#344](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/344): Bump the github-actions group with 3 updates
- [#345](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/345): Bump the nuget-dependencies group with 3 updates
- [#339](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/339): Bump the nuget-dependencies group with 3 updates
- [#338](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/338): Bump the nuget-dependencies group with 2 updates
- [#337](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/337): Bump the github-actions group with 2 updates
- [#334](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/334): Bump the github-actions group with 2 updates

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.5...v0.12.6

## [v0.12.5](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.5)

### :art: Renderers :art:
- [#314](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/314): Prevent truncated inline HTML from leaving an unbalanced Spectre markup style scope and throwing `InvalidOperationException`
  - ```markdown
    Text with <span>html
    ```
  - Text with <span>html
  - Before
    💥 You get an exception that looks something like this
    ```
    System.InvalidOperationException: Unbalanced markup stack. Did you forget to close a tag?
       at Spectre.Console.AnsiMarkup.Parse(String markup, Nullable`1 style)
    ```
  - After
    <img alt="Text with &lt;span&gt;html rendered with &lt;span&gt;html highlighted in green, without an exception" src="https://github.com/user-attachments/assets/2193c6a5-5ed9-493f-91d2-899b564802bb" />

### :wrench: Internal Improvements :wrench:
- [#330](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/330): Scope the scheduled Markdown robustness workflow to the property-based suite and scale its fixed scheduled seed list from 24 to 2,400 (115,200 render cases).
- [#329](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/329): Scale the property-based Markdown robustness suite from 192 to 1,152 scheduled render cases (8 to 24 fixed seeds and 12 to 24 cases per seed); the scheduled `net8.0` run completed in 56.78 seconds, leaving 423.22 seconds before its 8-minute guard.
- [#326](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/326): Add deterministic grammar-driven Markdown generation with replayable seeds, bounded shrinking diagnostics, and an environment-controlled render budget (two seeds by default; all explicit seeds when `CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_BUDGET=scheduled`).
- [#327](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/327): Add a weekly, manually dispatchable Ubuntu workflow for the bounded property-based Markdown robustness suite on `net8.0` and `net10.0`.
- [#325](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/325): Enforce a per-test-method `[Timeout]` (via new named `TestTimeouts.Unit`/`Render`/`Suite` tiers) across all four test assemblies, with a convention test that fails if any `[TestMethod]`/`[DataTestMethod]` is missing one.
- [#323](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/323): Harden `TableFrame` against zero-row Markdig tables and out-of-bounds cell writes with actionable table and row diagnostics.
- [#322](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/322): Harden renderer markup escaping with focused escaped metadata regression coverage.
- [#321](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/321): Harden renderer stack-balance diagnostics with render-end verification, guarded pop/peek operations, and structural checks that each renderer restores the frame, style, table, list, and link-frame depths it inherited.
- [#320](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/320): Add a convention test that enforces derived Markdown renderer registration before their handled base types.
- [#317](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/317): Add deterministic corpus mutation suite
- [#312](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/312): Add deterministic truncation suite for streaming and partial Markdown
- [#310](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/310): Add shared RenderRobustness test harness

### :copilot: Agentic Workflows :copilot:
- [#331](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/331): Expand code-style bot coverage to qualifying desktop Copilot PRs

### :writing_hand: Documentation :writing_hand:
- [#333](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/333): Prep for 0.12.5 release

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.37.6` | `v4.37.7` | [Diff](https://github.com/github/codeql-action/compare/v4.37.6...v4.37.7) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.37.6` | `v4.37.7` | [Diff](https://github.com/github/codeql-action/compare/v4.37.6...v4.37.7) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.8.1` | `18.9.0` | [Diff](https://github.com/microsoft/vstest/compare/v18.8.1...v18.9.0) |

- [#319](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/319): Bump the nuget-dependencies group with 1 update
- [#318](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/318): Bump the github-actions group with 2 updates

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.4...v0.12.5

## [v0.12.4](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.4)

### :art: Renderers :art:
- [#300](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/300): Prevent a `NullReferenceException` when rendering an unclosed, empty fenced code block
  - ````markdown
    ```csharp
    ````
  - ```csharp
  - Before
    💥 You get an exception that looks something like this
    ```
    System.NullReferenceException: Object reference not set to an instance of an object.
      at void BoxOfYellow.ConsoleMarkdownRenderer.Spectre.ObjectRenderers.ConsoleRendererBase.AddFilledBlockImplementation(LeafBlock block, Style style, string indent, string fence) in
         /Users/boxofyellow/Repos/ConsoleMarkdownRenderer/ConsoleMarkdownRenderer.Spectre/ObjectRenderers/ConsoleRendererBase.cs:166
    ```
  - After
    <img alt="Empty code block rendered as an empty panel with a truncated c… language label" src="https://github.com/user-attachments/assets/c37832cc-1c46-4f2b-aa3e-b046320590ac" />

### :copilot: Agentic Workflows :copilot:
- [#298](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/298): Remove the weekly `schedule` trigger from the Dependency Feature Scout workflow — it now runs only when `ConsoleMarkdownRenderer.Spectre/ConsoleMarkdownRenderer.Spectre.csproj` is updated (plus `workflow_dispatch`)
- [#297](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/297): Bump gh-aw from 0.84.3 to 0.86.2
- [#293](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/293): Fix the Dependency Feature Scout workflow reporting missing data — set `tools.github.min-integrity: none` so the agent can read every previously filed `dependency-feature-scout` issue (the default public-repo `approved` integrity level was filtering out most of them, breaking the de-duplication inventory)
- [#287](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/287): Harden the Dependency Feature Scout workflow against duplicate issues — enable fuzzy `deduplicate-by-title` on the `create-issue` safe output, and require the agent to build a full inventory of previously filed issues (open and closed, including `not_planned`/`duplicate`) and match candidates by underlying capability before filing
- [#289](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/289): After running `gh aw upgrade`

### :pencil: Documentation :pencil:
- [#301](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/301): Prep for 0.12.4 release
- [#291](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/291): Document the `COPILOT_GITHUB_TOKEN` Actions secret used by the agentic workflows — what it authenticates (the Copilot CLI engine) and the least-privilege *Copilot Requests* permission it needs, in a new [`docs/copilot_github_token.md`](copilot_github_token.md)
- [#281](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/281): [code-style-guide-bot] Update code-style.md with recurring review feedback (last 6 months)

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.37.4` | `v4.37.6` | [Diff](https://github.com/github/codeql-action/compare/v4.37.4...v4.37.6) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.37.4` | `v4.37.6` | [Diff](https://github.com/github/codeql-action/compare/v4.37.4...v4.37.6) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.10` | `10.0.11` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.10...v10.0.11) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) | `10.0.301` | `10.0.400` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.301...v10.0.400) |

- [#294](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/294): Bump the github-actions group with 2 updates
- [#295](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/295): Bump the nuget-dependencies group with 2 updates
- [#290](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/290): Bump the github-actions group across 1 directory with 2 updates

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.3...v0.12.4

## [v0.12.3](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.3)

### :art: Renderers :art:
- [#267](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/267): Hide the header row for grid tables (`UseGridTables()`) that have no header, rendering the first row as data instead of a styled header
  - ```markdown
    +---+---+---+
    | 1 | 2 | 3 |
    +---+---+---+
    | 4 | 5 | 6 |
    +---+---+---+
    | 7 | 8 | 9 |
    +---+---+---+
    ```
  - Rendered
    +---+---+---+
    | 1 | 2 | 3 |
    +---+---+---+
    | 4 | 5 | 6 |
    +---+---+---+
    | 7 | 8 | 9 |
    +---+---+---+
  - Before
    <img alt="Headerless grid table with 1 2 3 separated from the other rows as a header" src="https://github.com/user-attachments/assets/11bf7e7d-ae14-460a-8664-0295ee6917b2" />
  - After
    <img alt="Headerless grid table with 1 2 3 rendered as a data row alongside 4 5 6 and 7 8 9" src="https://github.com/user-attachments/assets/e31d65ac-5c18-4aa7-b4d9-a03173968a03" />

- [#253](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/253): Syntax-highlight `json` fenced code blocks with Spectre.Console.Json
  - ````markdown
    ```json
    {
      "name": "value",
      "count": 3,
      "enabled": true,
      "items": [1, 2],
      "extra": null
    }
    ```
    ````
  - Rendered
    ```json
    {
      "name": "value",
      "count": 3,
      "enabled": true,
      "items": [1, 2],
      "extra": null
    }
    ```
  - Before
    <img alt="JSON code block in a json panel, all text yellow on a blue background" src="https://github.com/user-attachments/assets/8e8b552b-2841-4518-8b96-c3d3146dfa44" />
  - After
    <img alt="JSON code block in a json panel with keys, strings, numbers, booleans and null in different colors" src="https://github.com/user-attachments/assets/d7184a7e-e8b4-422d-a354-7b6e0fa82479" />

- [#242](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/242): Recognize GitHub-style alert blocks nested in lists and other containers
  - ```markdown
    1. Prepare the operation.
       > [!WARNING]
       > This deletes data.
    ```
  - Rendered
    1. Prepare the operation.
       > [!WARNING]
       > This deletes data.
  - Before
    <img alt="Warning alert inside a numbered list rendered as a plain quote with the literal [!WARNING] marker" src="https://github.com/user-attachments/assets/d9ecbe62-b1fe-4f03-9efa-e6d4eb690560" />
  - After
    <img alt="Warning alert inside a numbered list rendered as a yellow panel titled WARNING" src="https://github.com/user-attachments/assets/7738a188-adb1-4618-ab5e-ad782528e2a3" />

- [#241](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/241): Fill code block background across full panel width
  - ````markdown
    ```C#
    if (a > 5 && a < 10)
    {
      foo();
    }
    ```
    ````
  - Rendered
    ```C#
    if (a > 5 && a < 10)
    {
      foo();
    }
    ```
  - Before
    <img alt="C# code block in a panel with the blue background only behind the text on each line" src="https://github.com/user-attachments/assets/a0de86d0-8fae-4bee-b588-e3e16f891726" />
  - After
    <img alt="C# code block in a panel with the blue background filling the full width" src="https://github.com/user-attachments/assets/803e0300-907e-421e-a302-61e468ace9cb" />

- [#240](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/240): Enable CJK-friendly emphasis parsing in the Markdig pipeline
  - ```markdown
    私は**「重要」**だと思う
    ```
  - Rendered
    私は**「重要」**だと思う
  - Before
    <img alt="Japanese sentence with literal ** around 「重要」 instead of bold" src="https://github.com/user-attachments/assets/6fadaa80-36aa-4847-95b2-74a7396b2c5a" />
  - After
    <img alt="Japanese sentence with 「重要」 in bold" src="https://github.com/user-attachments/assets/9e1295fc-f993-4d37-be69-7623ec9b4867" />

- [#239](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/239): Respect LineBreakInline.IsHard so soft line breaks render as spaces
  - ```markdown
    > line one
    > line two
    > 
    > A real new line
    ```
  - Rendered
    > line one
    > line two
    > 
    > A real new line
  - Before
    <img alt="Quote with line one and line two on separate lines, then A real new line" src="https://github.com/user-attachments/assets/c816420b-74ed-42b4-8039-44af26155045" />
  - After
    <img alt="Quote with line one line two joined on one line, then A real new line" src="https://github.com/user-attachments/assets/77d659e8-1f27-4ace-8689-9ce85bf8d9cd" />

### :copilot: Agentic Workflows :copilot:
- [#277](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/277): Allow the pr-subset-mirror workflow to mirror changes to any file (set `create-pull-request` `protected-files: allowed`)
- [#275](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/275): Add pr-subset-mirror agentic workflow
- [#265](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/265): after running gh aw upgrade

### :writing_hand: Documentation :writing_hand:
- [#280](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/280): Prep for 0.12.3 release

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [actions/checkout](https://github.com/actions/checkout) | `v7.0.0` | `v7.0.1` | [Diff](https://github.com/actions/checkout/compare/v7.0.0...v7.0.1) |
| [actions/setup-dotnet](https://github.com/actions/setup-dotnet) | `v5.4.0` | `v6.0.0` | [Diff](https://github.com/actions/setup-dotnet/compare/v5.4.0...v6.0.0) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.36.3` | `v4.37.4` | [Diff](https://github.com/github/codeql-action/compare/v4.36.3...v4.37.4) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.36.3` | `v4.37.4` | [Diff](https://github.com/github/codeql-action/compare/v4.36.3...v4.37.4) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.9` | `10.0.10` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.9...v10.0.10) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.7.0` | `18.8.1` | [Diff](https://github.com/microsoft/vstest/compare/v18.7.0...v18.8.1) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) | `10.0.300` | `10.0.301` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.300...v10.0.301) |
| [MSTest.TestAdapter](https://www.nuget.org/packages/MSTest.TestAdapter) | `4.2.3` | `4.3.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.2.3...v4.3.3) |
| [MSTest.TestFramework](https://www.nuget.org/packages/MSTest.TestFramework) | `4.2.3` | `4.3.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.2.3...v4.3.3) |
| [Spectre.Console](https://www.nuget.org/packages/Spectre.Console) | `0.57.1` | `0.57.2` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.57.1...0.57.2) |
| [Spectre.Console.Testing](https://www.nuget.org/packages/Spectre.Console.Testing) | `0.57.1` | `0.57.2` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.57.1...0.57.2) |

- [#274](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/274): Bump MSTest.TestAdapter and MSTest.TestFramework
- [#278](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/278): Mirror subset of [#273](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/273): Bump the github-actions group across 1 directory with 3 updates (eligible files only)
- [#268](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/268): Bump the github-actions group across 1 directory with 4 updates
- [#248](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/248): Update CodeQL action to v4.37.0
- [#244](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/244): Bump the nuget-dependencies group with 4 updates
- [#258](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/258): Bump the nuget-dependencies group with 5 updates

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.2...v0.12.3

## [v0.12.2](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.2)

### :art: Renderers :art:
- [#229](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/229): Render quoted text (`QuoteBlock`) with a single vertical bar along the left edge that spans the height of the quote, instead of drawing a full box around it. The bar is exposed as the reusable `TextTableBorder.QuoteBlock` (Spectre `QuoteBlockTableBorder.QuoteBlock`) border.
  - ```markdown
    > And this a quote
    > That has some lists
    > 1. Item one in the list
    > 1. Item two with some `code`
    ```
  - Rendered
    > And this a quote
    > That has some lists
    > 1. Item one in the list
    > 1. Item two with some `code`
  - Before
    <img alt="Quote containing a numbered list, drawn inside a full box" src="https://github.com/user-attachments/assets/2659fa86-4837-4552-b7bb-73fd9362464b" />
  - After
    <img alt="Quote containing a numbered list, drawn with a single vertical bar on the left" src="https://github.com/user-attachments/assets/c3f21d2d-c256-48fa-b737-1f3f3eb26776" />

- [#227](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/227): Render math blocks and fenced code block info in Spectre `Panel` widgets when the label/info is present, with configurable `MathBlockPanelBorder` and `FencedCodeBlockInfoPanelBorder` styling (both default to `BoxBorder.Rounded`).
  - ````markdown
    $$
    \int_0^1 x^2 dx
    $$

    ```python
    print('hello')
    ```
    ````
  - Rendered
    $$
    \int_0^1 x^2 dx
    $$

    ```python
    print('hello')
    ```
  - Before
    <img alt="Math block and Python code block rendered as highlighted text without panels" src="https://github.com/user-attachments/assets/862843b9-6c35-4317-8e8f-ecfde0613568" />
  - After
    <img alt="Math block and Python code block each in a panel labelled Math and python" src="https://github.com/user-attachments/assets/107ac7fb-6e4b-4019-b0fd-b0ba95ac5098" />

- [#225](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/225): Enable live search on the link-navigation `SelectionPrompt` so long lists of links can be filtered by typing
- [#224](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/224): Render GitHub-style alert blocks in Spectre `Panel` widgets by default, with configurable `AlertPanelBorder` styling.
  - ```markdown
    > [!NOTE]
    > Useful information that users should know.

    > [!WARNING]
    > Urgent info that needs attention.
    ```
  - Rendered
    > [!NOTE]
    > Useful information that users should know.

    > [!WARNING]
    > Urgent info that needs attention.
  - Before
    <img alt="NOTE and WARNING alerts in plain boxes, with colored [NOTE] and [WARNING] labels inside" src="https://github.com/user-attachments/assets/3d783b03-5ebd-4fc1-9dc7-280795cd2d18" />
  - After
    <img alt="NOTE and WARNING alerts in blue and yellow rounded panels, with the kind in each panel title" src="https://github.com/user-attachments/assets/66301aad-397f-4f55-be63-3a682d72f50c" />


- [#214](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/214): Add a dedicated renderer for GitHub-style alert blocks (`AlertBlock`) that renders the kind label with a configurable per-kind style (`AlertNote`, `AlertTip`, `AlertImportant`, `AlertWarning`, `AlertCaution`).
  - ```markdown
    > [!NOTE]
    > Useful information that users should know.

    > [!WARNING]
    > Urgent info that needs attention.
    ```
  - Rendered
    > [!NOTE]
    > Useful information that users should know.

    > [!WARNING]
    > Urgent info that needs attention.
  - Before
    <img alt="NOTE and WARNING alerts rendered as plain boxed quotes with no kind label" src="https://github.com/user-attachments/assets/a91cafe5-f848-453c-8ff4-a32844a31eab" />
  - After
    <img alt="NOTE and WARNING alerts in plain boxes, with colored [NOTE] and [WARNING] labels inside" src="https://github.com/user-attachments/assets/3d783b03-5ebd-4fc1-9dc7-280795cd2d18" />

- [#198](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/198): Add `DisplayOptions.TableExpand` for opt-in full-width Markdown table rendering
- [#200](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/200): Render Markdig citation inline syntax with a configurable `Citation` style.
  - ```markdown
    Use inline citations such as ^^The C Programming Language^^ within prose.
    ```
  - Rendered
    Use inline citations such as ^^The C Programming Language^^ within prose.
  - Before
    <img alt="Sentence with the citation this note rendered as plain text" src="https://github.com/user-attachments/assets/5516e548-ca0f-435c-ad64-1f2ed50ad50e" />
  - After
    <img alt="Sentence with the citation this note rendered in italic" src="https://github.com/user-attachments/assets/7ab42b4c-c12c-4e14-9f2a-bf0a1e5b7bcc" />

### :wrench: Internal Improvements :wrench:
- [#226](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/226): Forward arguments from `scripts/build-all.sh` and `scripts/test-all.sh` to `dotnet`.
- [#219](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/219): Expand `ApiLeakChecker` fixture coverage for protected-internal members, protected nested types, operator operands, conversion sources, and object-valued attribute arguments, and inspect module-level attributes
- [#207](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/207): Add Spectre package to API compatibility checks
- [#196](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/196): Fix warning
- [#216](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/216): Change to file scoped namespaces
- [#217](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/217): Fix `ApiLeakChecker` to inspect generic and function-pointer components and assembly-level attributes, closing false-negative gaps

### :writing_hand: Documentation :writing_hand:
- [#218](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/218): Shorten `ConsoleMarkdownRenderer.Example/data/example.md` by collapsing repeated text-formatting demos onto single lines, reducing vertical space while keeping every example
- [#210](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/210): [code-style-guide-bot] Update code-style.md with recurring review feedback (last 6 months)
- [#215](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/215): Add note about code comments
- [#228](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/228): [code-style-guide-bot] Update code-style.md with recurring review feedback (last 6 months)
- [#233](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/233): Prep for 0.12.2 release

### :copilot: Agentic Workflows :copilot:
- [#197](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/197): Allow the code-style-guide-bot to also update `docs/CHANGELOG.md`
- [#199](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/199): Recompile the agentic workflow lock files with gh-aw `v0.80.9` so the `github/gh-aw-actions/setup` references are updated the correct way
- [#202](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/202): Recompile the agentic workflows with gh-aw so the `github/gh-aw-actions/setup` and `setup-cli` actions in `agentics-maintenance.yml` (and the lock files) are pinned to a full commit SHA instead of a version tag
- [#205](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/205): After running gh aw upgrade
- [#206](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/206): after running gh aw compile --dependabot
- [#209](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/209): Point agentic workflow at project with dependencies

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [actions/checkout](https://github.com/actions/checkout) | `v6.0.2` | `v7.0.0` | [Diff](https://github.com/actions/checkout/compare/v6.0.2...v7.0.0) |
| [actions/setup-dotnet](https://github.com/actions/setup-dotnet) | `v5.2.0` | `v5.4.0` | [Diff](https://github.com/actions/setup-dotnet/compare/v5.2.0...v5.4.0) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.35.5` | `v4.36.3` | [Diff](https://github.com/github/codeql-action/compare/v4.35.5...v4.36.3) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.35.5` | `v4.36.3` | [Diff](https://github.com/github/codeql-action/compare/v4.35.5...v4.36.3) |
| [Markdig](https://www.nuget.org/packages/Markdig) | `1.2.0` | `1.3.2` | [Diff](https://github.com/xoofx/markdig/compare/1.2.0...1.3.2) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.8` | `10.0.9` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.8...v10.0.9) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.5.1` | `18.7.0` | [Diff](https://github.com/microsoft/vstest/compare/v18.5.1...v18.7.0) |
| [Spectre.Console](https://www.nuget.org/packages/Spectre.Console) | `0.55.2` | `0.57.1` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.55.2...0.57.1) |
| [Spectre.Console.Testing](https://www.nuget.org/packages/Spectre.Console.Testing) | `0.55.2` | `0.57.1` | [Diff](https://github.com/spectreconsole/spectre.console/compare/0.55.2...0.57.1) |

- [#231](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/231): Update the pinned `github/codeql-action` workflow actions from `v4.36.2` to `v4.36.3`.
- [#211](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/211): Bump NuGet dependencies and update Spectre border mappings
- [#203](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/203): Bump the github-actions group across 1 directory with 6 updates

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.1...v0.12.2

## [v0.12.1](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.1)

### :wrench: Internal Improvements :wrench:
- [#195](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/195): Fix NuGet publish

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.12.0...v0.12.1

## [v0.12.0](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.12.0)

> [!WARNING]
> This change includes minor breaking changes
> https://github.com/boxofyellow/ConsoleMarkdownRenderer/blob/main/docs/migration_v0.12.0.md

### :art: Renderers :art:
- [#169](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/169): Expand NamedColor to cover the main Spectre.Console palette
- [#168](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/168): Expose configurable Spectre.Console table border style via DisplayOptions
- [#170](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/170): Add RuleHeaderStyle for rendering headings as titled Spectre.Console Rule dividers
- [#165](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/165): Render Markdig FooterBlock content
  - ```markdown
    ^^ This is a document footer with **bold** content.
    ^^ Footer lines are prefixed with `^^` in the Markdown source.
    ```
  - Rendered
    ^^ This is a document footer with **bold** content.
    ^^ Footer lines are prefixed with `^^` in the Markdown source.
  - Before
    <img width="407" height="42" alt="Footer lines rendered as ordinary paragraph text" src="https://github.com/user-attachments/assets/7d52bfd6-5f85-49da-933c-e5da1b505754" />
  - After
    <img width="426" height="77" alt="Footer lines rendered in dim italic below a horizontal line, inside a box" src="https://github.com/user-attachments/assets/8580cd93-6d6a-4395-965e-eca1e930682c" />
- [#167](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/167): Render Markdig YAML front matter blocks
  - ```markdown
    ---
    title: Example Document
    author: Jane Doe
    tags:
      - markdown
      - console
    ---

    ## Hello
    ```
  - Rendered
    ---
    title: Example Document
    author: Jane Doe
    tags:
      - markdown
      - console
    ---

    ## Hello
  - Before
    <img width="179" height="160" alt="YAML front matter rendered as plain text between horizontal lines, followed by the Hello heading" src="https://github.com/user-attachments/assets/12acafa6-5e1b-4e6c-9a96-2dd231eff7b6" />
  - After
    <img width="179" height="160" alt="YAML front matter in dim italic with the --- fences kept, followed by the Hello heading" src="https://github.com/user-attachments/assets/b6f0d40d-0fad-445a-be9b-5774c48d3e65" />
- [#166](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/166): Render SmartyPants typographic substitutions in prose
  - ```markdown
    She said "Hello" -- this is 'great' --- with so on...
    ```
  - Rendered
    She said "Hello" -- this is 'great' --- with so on...
  - Before
    <img width="387" height="26" alt="Sentence with straight quotes, --, --- and ... left as typed" src="https://github.com/user-attachments/assets/6918e08d-a579-4674-bf21-2ffdd576bbf9" />
  - After
    <img width="354" height="23" alt="Sentence with curly quotes, en and em dashes, and an ellipsis character" src="https://github.com/user-attachments/assets/bbf2c8be-11ec-4417-bbce-5b4ff4dcc915" />


### :wrench: Internal Improvements :wrench:
- [#191](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/191): Large refactoring
  - Creation of `ConsoleMarkdownRenderer.Spectre` project to isolate Spectre.Console-specific code from the core library
- [#171](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/171): Refactor `TextStyleExtensions` Spectre.Console mapping dictionaries to use a single static generic `BuildMap<TFrom, TTo>` helper, Use the generic `Enum.GetValues<TEnum>()` / `Enum.GetNames<TEnum>()` overloads throughout the codebase and tests, and share `ValidateEnumCoverage` via a new `EnumCoverage` test helper

---

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.11.1...v0.12.0

## [v0.11.1](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.11.1)

### :art: Renderers :art:
- [#161](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/161): Remove ShowAbbreviationTitle option
- [#143](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/143): Honor Markdown pipe-table column alignment in ConsoleTableRenderer
  - ``` markdown
    | left | center | right |
    | :--- | :----: | ----: |
    | a | b | c |
    | dd | ee | ff | 
    ```
  - Render
    | left | center | right |
    | :--- | :----: | ----: |
    | a | b | c |
    | dd | ee | ff |
  - Before
    <img width="222" height="97" alt="Table with left, center and right columns, all cells left-aligned" src="https://github.com/user-attachments/assets/fce577de-34d3-478f-9cd5-611617e640f1" />
  - After
    <img width="222" height="97" alt="Table with the center column centered and the right column right-aligned" src="https://github.com/user-attachments/assets/3ba697ad-8197-453d-894a-c1893edaf12c" />
- [#132](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/132): Render Markdig CustomContainer admonition blocks
  - ```markdown
    :::note
    This is a *note* admonition with **bold** content.
    :::
    ```
  - Rendered
    :::note
    This is a *note* admonition with **bold** content.
    :::
  - Before
    <img width="314" height="22" alt="Note admonition rendered as a plain paragraph" src="https://github.com/user-attachments/assets/17f529a2-17c3-4a18-bd47-145befff5acb" />
  - After
    <img width="338" height="58" alt="Note admonition rendered in a box with a bold note label" src="https://github.com/user-attachments/assets/6b66b0fd-9cfa-4b40-8733-236ed5ab4b39" />
- [#133](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/133): Emit OSC 8 terminal hyperlinks from WriteLink via Spectre Markup
- [#142](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/142): Render Markdig Figure and FigureCaption blocks
  - ```markdown
    ^^^ A descriptive caption for the figure.
    ![sample](http://example.com/img.png)
    ^^^
    ```
  - Rendered
    ^^^ A descriptive caption for the figure.
    ![sample](http://example.com/img.png)
    ^^^
  - Before
    <img width="267" height="19" alt="Figure rendered as just the image link, with the caption missing" src="https://github.com/user-attachments/assets/64547b87-32eb-48d8-954b-c547443595f3" />
  - After
    <img width="293" height="66" alt="Figure rendered in a box with the italic caption above the image link" src="https://github.com/user-attachments/assets/0d44e717-9397-4bbf-8a95-2ab942e25140" />
- [#144](https://github.com/boxofyellow/ConsoleMarkdownRenderer): Expose Spectre.Console Rule style for thematic breaks
- [#145](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/145): Render Markdig MathInline and MathBlock nodes
  - ```markdown
    Inline math $E = mc^2$ and block math:

    $$
    \int_0^1 x^2 dx = \frac{1}{3}
    $$
    ```
  - Rendered
    Inline math $E = mc^2$ and block math:

    $$
    \int_0^1 x^2 dx = \frac{1}{3}
    $$
  - Before
    <img width="264" height="60" alt="Inline math missing from the sentence, and block math styled like code" src="https://github.com/user-attachments/assets/223966a1-956a-42c2-acb2-17f23d682484" />
  - After
    <img width="264" height="60" alt="Inline and block math both highlighted in magenta" src="https://github.com/user-attachments/assets/c3be7ff6-0267-4c2a-98f0-48b6b913ef38" />

### :wrench: Internal Improvements :wrench:
- [#129](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/129): Use ConfigureAwait(false) on awaits in published library code
- [#131](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/131): Use raw string literals for multi-line AssertCrossPlatStringMatch arguments
- [#146](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/146): Skip CI workflows for `docs/**` and `README.md` changes; restrict API Compatibility Check to `*.cs`/`*.csproj` changes
- [#153](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/153): Make DisplayOptions JSON-deserializable

### :copilot: Agentic Workflows :copilot:
- [#130](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/130): Restrict dependency-feature-scout push trigger to main branch
- [#135](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/135): Add code-style-guide-bot agentic workflow
- [#137](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/137): Fix unpinned actions/github-script@v9 in agentic workflow lock; document SHA-pin rule

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [codecov/codecov-action](https://github.com/codecov/codecov-action) | `v6.0.0` | `v6.0.1` | [Diff](https://github.com/codecov/codecov-action/compare/v6.0.0...v6.0.1) |
| [coverlet.collector](https://www.nuget.org/packages/coverlet.collector) | `10.0.0` | `10.0.1` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.0.0...v10.0.1) |
| [coverlet.msbuild](https://www.nuget.org/packages/coverlet.msbuild) | `10.0.0` | `10.0.1` | [Diff](https://github.com/coverlet-coverage/coverlet/compare/v10.0.0...v10.0.1) |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.35.4` | `v4.35.5` | [Diff](https://github.com/github/codeql-action/compare/v4.35.4...v4.35.5) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.35.4` | `v4.35.5` | [Diff](https://github.com/github/codeql-action/compare/v4.35.4...v4.35.5) |
| [github/gh-aw-actions/setup-cli](https://github.com/github/gh-aw-actions/tree/main/setup-cli) | `v0.74.2` | `v0.75.0` | [Diff](https://github.com/github/gh-aw-actions/compare/v0.74.2...v0.75.0) |
| [github/gh-aw/actions/setup](https://github.com/github/gh-aw/tree/main/actions/setup) | `v0.74.2` | `v0.74.8` | [Diff](https://github.com/github/gh-aw/compare/v0.74.2...v0.74.8) |

- [#159](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/159): Bump gh-aw setup action SHA in agentic workflow lock files
- [#160](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/160): Bump the github-actions group across 1 directory with 3 updates
- [#158](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/158): Bump coverlet.collector and coverlet.msbuild

### :writing_hand: Documentation :writing_hand:
- [#134](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/134): Enhance documentation for renderer addition process
- [#139](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/139): [code-style-guide-bot] Update code-style.md with recurring review feedback (last 6 months)
- [#140](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/140): Add links to coding style guide
- [#147](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/147): Add rebase guide
- [#148](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/148): Point readme to change log
- [#164](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/164): Prep for 0.11.1 release
---

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.11.0...v0.11.1

## [v0.11.0](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases/tag/v0.11.0)

> [!WARNING]
> This change includes minor breaking changes
> https://github.com/boxofyellow/ConsoleMarkdownRenderer/blob/main/docs/migration_v0.11.0.md

### :warning: Minor API Cleanup :warning:
- [#117](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/117): Seal some classes

### :art: Renderers :art:
- [#108](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/108): Add ConsoleObjectRenderer support for Markdig DefinitionList, DefinitionItem, and DefinitionTerm
  - ```markdown
    Apple
    :   A fruit that is red or green.
    
    Orange
    :   A citrus fruit.
    :   Also a color.
    ```
  - Rendered
    Apple
    :   A fruit that is red or green.
    
    Orange
    :   A citrus fruit.
    :   Also a color.
  - Before
    <img width="211" height="51" alt="Definition list showing only the definitions, without the terms Apple and Orange" src="https://github.com/user-attachments/assets/10a0117d-c9b5-4d70-b9b3-b48ae2f38c46" />
  - After
    <img width="254" height="115" alt="Definition list in a box with the bold terms Apple and Orange above their definitions" src="https://github.com/user-attachments/assets/5f0cb9db-56c7-49c4-a159-30ee60981c51" />
- [#112](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/112): Render Markdig EmojiInline nodes with DisplayOptions.Emojis gate
  - ```markdown
    :smile: :-) 😅
    ```
  - Rendered
    :smile: :-) 😅
  - Before
    <img width="110" height="20" alt="Literal :smile: and :-) shortcodes next to one emoji" src="https://github.com/user-attachments/assets/76a60e22-6351-4d19-9118-606f7c8df781" />
  - After
    <img width="67" height="19" alt="Three emoji, with :smile: and :-) converted" src="https://github.com/user-attachments/assets/a21a9aa7-0cad-4cd5-9cdf-fe2e74a649fa" />
- [#113](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/113): Render headings via Spectre.Console FigletText (IHeaderStyle, default H1)
   - ```markdown
     # Header 1
     text 1
     ## Header 2
     text 2
     ```
   - Rendered
     # Header 1
     text 1
     ## Header 2
     text 2
   - Before
     <img width="110" height="124" alt="Headings rendered as highlighted # Header 1 # and ## Header 2 ## text" src="https://github.com/user-attachments/assets/363b188b-af98-4cd1-ab46-011d37433f6d" />
   - After
     <img width="370" height="186" alt="Header 1 rendered as large FIGlet ASCII art, with ## Header 2 ## still highlighted text" src="https://github.com/user-attachments/assets/29af19fd-a50b-4b7d-abea-22e65ef4e13a" />

### :writing_hand: Documentation :writing_hand:
- [#89](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/89): Fix Downloads badge link in README.md
- [#90](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/90): Fix the readme one last time
- [#103](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/103): docs: add guide for adding a new console renderer
- [#118](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/118): docs: add CHANGELOG with Upcoming Changes section

### :copilot: Agentic Workflows :copilot:
- [#91](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/91): Add dependency-feature-scout agentic workflow
- [#92](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/92): Fix dependency-feature-scout workflow by SHA-pinning all actions
- [#93](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/93): Initialize repository for GitHub Agentic Workflows
- [#94](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/94): Downgrade gh-aw extension version to v0.71.1
- [#95](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/95): Fix Dependency Feature Scout: move gh-aw actions-source checkout under `$GITHUB_WORKSPACE`
- [#96](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/96): Fix Dependency Feature Scout: preserve gh-aw actions-source across secondary checkouts
- [#97](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/97): Recompile dependency-feature-scout to fix missing clean.sh (exit 127) and SHA-pin all actions
- [#104](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/104): dependency-feature-scout: cap open issues at 7, never close existing, link to renderer guide
- [#110](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/110): Harden dependency-feature-scout workflow against prompt injection from untrusted content

### :package: Dependencies :package:

| Dependency | From | To | Diff |
| --- | --- | --- | --- |
| [github/codeql-action/analyze](https://github.com/github/codeql-action/tree/main/analyze) | `v4.35.3` | `v4.35.4` | [Diff](https://github.com/github/codeql-action/compare/v4.35.3...v4.35.4) |
| [github/codeql-action/init](https://github.com/github/codeql-action/tree/main/init) | `v4.35.3` | `v4.35.4` | [Diff](https://github.com/github/codeql-action/compare/v4.35.3...v4.35.4) |
| [github/gh-aw-actions/setup-cli](https://github.com/github/gh-aw-actions/tree/main/setup-cli) | `v0.71.5` | `v0.74.2` | [Diff](https://github.com/github/gh-aw-actions/compare/v0.71.5...v0.74.2) |
| [github/gh-aw/actions/setup](https://github.com/github/gh-aw/tree/main/actions/setup) | `v0.71.5` | `v0.74.2` | [Diff](https://github.com/github/gh-aw/compare/v0.71.5...v0.74.2) |
| [Markdig](https://www.nuget.org/packages/Markdig) | `1.1.3` | `1.2.0` | [Diff](https://github.com/xoofx/markdig/compare/1.1.3...1.2.0) |
| [Microsoft.Extensions.Http](https://www.nuget.org/packages/Microsoft.Extensions.Http) | `10.0.7` | `10.0.8` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.7...v10.0.8) |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk) | `18.4.0` | `18.5.1` | [Diff](https://github.com/microsoft/vstest/compare/v18.4.0...v18.5.1) |
| [Microsoft.SourceLink.GitHub](https://www.nuget.org/packages/Microsoft.SourceLink.GitHub) | `10.0.203` | `10.0.300` | [Diff](https://github.com/dotnet/dotnet/compare/v10.0.203...v10.0.300) |
| [MSTest.TestAdapter](https://www.nuget.org/packages/MSTest.TestAdapter) | `4.2.1` | `4.2.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.2.1...v4.2.3) |
| [MSTest.TestFramework](https://www.nuget.org/packages/MSTest.TestFramework) | `4.2.1` | `4.2.3` | [Diff](https://github.com/microsoft/testfx/compare/v4.2.1...v4.2.3) |

- [#114](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/114): Update dependabot configuration for NuGet and GitHub Actions
- [#115](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/115): Bump the nuget-dependencies group with 3 updates
- [#116](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/116): Apply Dependabot #111: bump codeql-action, gh-aw-actions/setup-cli, gh-aw
- [#121](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/121): Bump the nuget-dependencies group with 5 updates
- [#120](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/120): Bump github/gh-aw-actions from 0.74.0 to 0.74.2 in the github-actions group across 1 directory
- [#126](https://github.com/boxofyellow/ConsoleMarkdownRenderer/pull/126): Bump gh-aw to v0.74.2 in dependency-feature-scout lock file

---

**Full Changelog**: https://github.com/boxofyellow/ConsoleMarkdownRenderer/compare/v0.10.1...v0.11.0

## Past Changes

See the [this project's releases](https://github.com/boxofyellow/ConsoleMarkdownRenderer/releases) but some notable changes

- [v0.10.0](https://github.com/boxofyellow/ConsoleMarkdownRenderer/blob/main/docs/migration_v0.10.0.md)
- [v0.9.0](https://github.com/boxofyellow/ConsoleMarkdownRenderer/blob/main/docs/migration_v0.9.0.md)
- [v0.8.0](https://github.com/boxofyellow/ConsoleMarkdownRenderer/blob/main/docs/migration_v0.8.0.md)
