# tsqr-e2e

`tsqr-e2e` is the release gate of TownSquare (TSQR). It holds no test cases. It starts the full stack and runs the own end-to-end (e2e) suite of every service.

## When it runs

Run it only before a production deploy. Run it from a platform release branch `release/<YYYY.MM.MICRO>`, for example `release/2026.12.1`. The workflow `.github/workflows/release-e2e.yml` runs on each push to a CalVer platform release branch (`release/20YY.*`). The SemVer releases of this repo, for example `release/0.1.1`, do not start it. You can also start it by hand with the input `release`.

## CI setup

- The workflow needs the secret `TSQR_REPOS_TOKEN`: a read token for the private `lstbob/tsqr-*` repos.
- Start it by hand with an empty `release` input to test the `main` branch of every repo.
- A deploy pipeline can call it with `workflow_call` before a production deploy.

## Where the tests live

- .NET services: each service repo has its own Reqnroll project in `tests/TSQR.<Name>.E2E/`. The template is in `tsqr-deploy/e2e/templates/dotnet/`.
- `tsqr-ui`: Playwright tests in TypeScript, in the `tsqr-ui` repo.
- `tsqr-deploy`: shell checks in `e2e/checks/`.
- The stack scripts are in `tsqr-deploy/e2e/`.

## Run it locally

1. Make sure Docker, .NET 10 and Node 22 are installed.
2. Make sure `tsqr-deploy/.env` exists in the work folder, or set `BISHOP_DEPLOY_ENV` to a `.env` file.
3. Run `./run-release.sh 2026.12.1`.

The script clones each repo into `work/<RELEASE>/`. It uses the branch `release/<RELEASE>` when the branch exists. Otherwise it uses `main`. It starts the stack, runs each suite in `suites.json`, and stops the stack. It prints a table with the result and the time of each suite. It exits with a non-zero code when a suite fails.

The script waits 61 seconds between two suites. Autheo allows 5 logins per minute for each client IP, and every suite signs in through the same gateway. In CI, `tsqr-deploy/e2e/ci-prepare.sh` makes the `.env` with throwaway secrets. The script packs `TSQR.Common` and `TSQR.Common.WebApi` from `tsqr-common` into a local NuGet feed, as the shared CI does, so the .NET suites need no GitHub Packages token.

A repo without an e2e suite is skipped with the line `SKIP <repo>: no e2e suite yet`.

## Files

| File | Use |
|---|---|
| `suites.json` | The suites to run, one for each repo |
| `run-release.sh` | The release runner |
