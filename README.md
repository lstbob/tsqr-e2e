# tsqr-e2e

`tsqr-e2e` is the release gate of TownSquare (TSQR). It holds no test cases. It starts the full stack and runs the own end-to-end (e2e) suite of every service.

## When it runs

Run it only before a production deploy. Run it from a platform release branch `release/<YYYY.MM.MICRO>`, for example `release/2026.12.1`. The workflow `.github/workflows/release-e2e.yml` runs on each push to a `release/**` branch. You can also start it by hand with the input `release`.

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

A repo without an e2e suite is skipped with the line `SKIP <repo>: no e2e suite yet`.

## Files

| File | Use |
|---|---|
| `suites.json` | The suites to run, one for each repo |
| `run-release.sh` | The release runner |
| `ci-env.sh` | Makes a `.env` with throwaway secrets for CI |
