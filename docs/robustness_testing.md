# Markdown robustness testing

The `Scheduled Markdown Robustness` workflow runs the bounded property-based
suite once each week at 04:23 UTC on Sunday and can also be started with
`workflow_dispatch`.

## Seeds

Each test run uses one **run seed** and derives the generator seeds from it, so
a run is fully reproducible from that single number:

- When `CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_SEED` is set, it is the run
  seed. An invalid value fails the run.
- Otherwise, `net10.0` picks a random run seed, so every run exercises new
  Markdown. `net8.0` uses a fixed run seed, because the Spectre.Console
  version it is pinned to still hangs on some inputs
  ([#316](https://github.com/boxofyellow/ConsoleMarkdownRenderer/issues/316)).

Every generated case is labelled `run=<run seed>, seed=<generator seed>,
case=<index>`. The label appears in the test name, the failure message, and the
TRX results. Failure messages also include the replay setting and a bounded
shrunk input.

To replay a whole run, use the same run seed and budget:

```shell
CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_SEED=<run seed> \
CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_BUDGET=scheduled \
  dotnet test --configuration Release --framework net10.0 \
    ConsoleMarkdownRenderer.Spectre.Tests
```

To replay a single case, call `MarkdownGenerator.GetCase(<generator seed>,
<index>)` and render the result at the reported width. Turn confirmed bugs into
fixed regression tests, because a later random run is unlikely to generate the
same input.

## Budgets

By default, all workflows and local runs exercise two derived seeds (96 render
cases: two seeds, 24 cases per seed, and two widths). The scheduled workflow
sets `CONSOLE_MARKDOWN_RENDERER_PROPERTY_TEST_BUDGET=scheduled` to exercise
2,400 derived seeds (115,200 render cases). The default seeds are the first
seeds of the scheduled set for the same run seed.

## Scheduled workflow

The workflow runs only `net10.0` on `ubuntu-latest`. The normal CI matrix
already covers the supported operating systems and `net8.0`. The workflow picks
the run seed before starting the tests and logs it as a notice. To replay a
run, start the workflow manually and enter that seed in the `seed` input.

The job has a 10-minute GitHub Actions timeout and an 8-minute command
timeout. A command-timeout error is labelled separately in the workflow log.
An MSTest `[Timeout]` is instead a test failure and is identified in the test
output. MSTest does not forcibly terminate a timed-out render thread, so this
workflow is a bounded diagnostic job rather than zombie-thread containment.

When a scheduled run reports an MSTest timeout, triage or fix that case first.
Treat any other failures from the same run as suspect until the focused suite
is rerun successfully with the same run seed. If the command timeout stops the
run before test results are written, the logged run seed still lets you replay
it. Failed jobs upload their TRX test results, retaining those diagnostics
after the runner is cleaned up.

GitHub runs scheduled workflows from the default branch. Therefore, the
workflow begins scheduling only after the property-based suite and this
workflow are merged to `main`.
