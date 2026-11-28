# tsqr-e2e conventions

- Put features in `features/<area>/`. Put step bindings in `src/TSQR.E2E/Steps/`.
- Reuse the existing steps before you write a new step.
- Tag each scenario with `@api` or `@ui`, and with `@REQ-n`.
- Do not use sleeps. Use Playwright auto-wait and `Expect`.
- Do not use a mocking library. The tests run against a real stack.
- Use xUnit. The scenarios run one after the other. Prove a concurrency rule with its own scenario.
- Do not add comments that narrate a change.
