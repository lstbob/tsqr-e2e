# tsqr-e2e conventions

- This repo holds no test cases. Put tests in the service repo that owns the behavior.
- .NET services use Reqnroll. Copy the template in `tsqr-deploy/e2e/templates/dotnet/`. `tsqr-ui` uses Playwright in TypeScript.
- Add a new service to `suites.json` when the service gets an e2e suite.
- Run this repo only before a production deploy, from a branch `release/<YYYY.MM.MICRO>`.
- Do not put real secrets in this repo. `ci-env.sh` makes throwaway secrets.
- Do not add comments that narrate a change.
