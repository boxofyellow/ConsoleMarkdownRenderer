# The Agentic Workflow GitHub App

The `pr-code-style-mirror` and `pr-subset-mirror` agentic workflows
(see [`.github/workflows/`](../.github/workflows/)) mirror an existing PR into a
new draft PR. Those source PRs can change files under `.github/workflows/` —
for example, Dependabot bumps of GitHub Actions.

Pushing a change to a workflow file requires the `workflows` permission, and
the `GITHUB_TOKEN` that Actions injects can never hold it. Without another
credential the push is rejected with:

```text
refusing to allow a GitHub App to create or update workflow `.github/workflows/<file>.yml` without `workflows` permission
```

gh-aw then falls back to opening an issue instead of a PR, and the
`finalize_mirror_changelog` job fails because no mirror PR exists.

## How the workflows use the app

Both workflows configure `safe-outputs.github-app` and set
`create-pull-request.allow-workflows: true`, as described in the gh-aw
[safe outputs reference](https://github.com/github/gh-aw/blob/main/.github/aw/safe-outputs-content.md).
The compiled `safe_outputs` and `conclusion` jobs mint a short-lived
installation token with `actions/create-github-app-token`, scoped to this
repository only. Between the two jobs, gh-aw requests these permissions:

- Actions: read (conclusion job)
- Checks: read (conclusion job)
- Contents: write
- Issues: write (fallback issues and run-status updates)
- Pull requests: write
- Workflows: write

The app token is used only by those safe-output jobs. It is never passed to
the agent job, so the agent and the untrusted content it processes cannot use
it. The `finalize_mirror_changelog` job still uses `GITHUB_TOKEN`, since it
only edits `docs/CHANGELOG.md`.

## When reading the source PR fails

The GitHub App settings above control publication, not source PR reads. The
`pr-subset-mirror` workflow uses read-only GitHub tools scoped to this repository.
It accepts the `none` integrity level because gh-aw's MCP gateway labels PR file
lists at that level even when the PR metadata is trusted. The workflow still
treats the file list and all PR content as untrusted data and stops without
creating a draft if it cannot read the complete file list.

## Setting up the app

1. Create a GitHub App owned by the repository owner (Settings → Developer
   settings → GitHub Apps → New GitHub App). It needs no webhook and no
   callback URL.
2. Grant these **repository permissions**: *Actions* and *Checks* set to
   **Read-only**; *Contents*, *Issues*, *Pull requests*, and *Workflows* set to
   **Read and write**. *Metadata: Read-only* is added automatically.
   For an existing installation, approve the added *Actions* and *Checks*
   permissions before running the mirror workflows compiled with gh-aw 1.4.8.
3. Install the app on `boxofyellow/ConsoleMarkdownRenderer` only.
4. Store the app's **Client ID** as an Actions repository **variable** named
   `APP_ID`:

   ```bash
   gh variable set APP_ID --repo boxofyellow/ConsoleMarkdownRenderer
   ```

5. Generate a private key for the app and store the `.pem` contents as an
   Actions repository **secret** named `APP_PRIVATE_KEY`:

   ```bash
   gh secret set APP_PRIVATE_KEY --repo boxofyellow/ConsoleMarkdownRenderer < path/to/key.pem
   ```

6. Run one of the mirror workflows against a PR that changes a workflow file
   and confirm the `safe_outputs` job creates a draft PR rather than a
   fallback issue.

If the variable or secret is missing, the `Generate GitHub App token` step
fails and no PR is created.
