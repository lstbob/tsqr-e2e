# tsqr-e2e

End-to-end (e2e) tests for TownSquare (TSQR). The tests use .NET 10, Reqnroll (Gherkin) and Microsoft.Playwright. One suite covers the API (through the gateway) and the web app.

## Run the tests

1. Start the stack, or use a stack that already runs.
2. Set the environment variables.
3. Run `dotnet test TSQR.E2E.sln`.

To start the stack, run the tests and stop the stack, run `scripts/run-local.sh`. Add `--filter "Category=api"` to run only some tests.

The first run downloads the Playwright chromium browser.

## Environment variables

| Variable | Default | Use |
|---|---|---|
| `TSQR_BASE_URL` | none (required) | Gateway URL, for example `http://127.0.0.1:5000` |
| `TSQR_UI_URL` | none (required for `@ui`) | Web app URL |
| `TSQR_ADMIN_EMAIL` | `admin@townssquare.local` | Admin sign-in |
| `TSQR_ADMIN_PASSWORD` | `ChangeMe!123` | Admin sign-in |
| `TSQR_HEADED` | `false` | Set to `true` to show the browser |

## Tags

- `@api`: the scenario calls the gateway. Run it with `--filter "Category=api"`.
- `@ui`: the scenario uses the browser. Run it with `--filter "Category=ui"`.
- `@REQ-n`: the requirement that the scenario covers.

When a `@ui` scenario fails, the suite saves a Playwright trace in `TestResults/traces/`.

## How bship uses this suite

bship runs `scripts/stack-up.sh`. The script starts the Docker stack and prints lines that start with `BSHIP_ENV`. bship sets these values as environment variables and runs `dotnet test`. At the end, bship runs `scripts/stack-down.sh`.

The script starts the `ui` service only when `BSHIP_GATE` is `e2e-ui` or `E2E_UI` is `1`.
