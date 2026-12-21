# Portfolio
A Personal Portfolio Website

The API's Scalar UI is available at `/scalar/v1` in the Development environment.
The OpenAPI document is available at `/openapi/v1.json`.

Running either test project with `dotnet test` collects code coverage.
Each project writes JSON, LCOV, OpenCover, and Cobertura files under
`TestResults/<project-name>/`; TeamCity service messages are written to test
output. The TRX test result is also kept in that project-specific directory.
Coverage files are overwritten on each run.

The Stryker dashboard API key is read from `STRYKER_DASHBOARD_API_KEY`; do not
store it in the repository. Set it in your terminal or CI secrets, then run
mutation testing from the API project directory:

```sh
cd apps/api
dotnet stryker --config-file ../../stryker-config.json --version "$(git branch --show-current)" --output ../../StrykerOutput
```

Stryker writes a Markdown summary under
`StrykerOutput/reports/mutation-report.md` in the repository root.
