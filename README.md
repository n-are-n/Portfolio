# 💼 Portfolio 🌐
🌐 A Personal Portfolio Website

The API's Scalar UI is available at `/scalar/v1` in the Development environment.
The OpenAPI document is available at `/openapi/v1.json`.

To build and run the API with Docker Compose from the repository root:

```sh
docker compose -f apps/api/docker-compose.yml up --build
```

The API is available at `http://localhost:5017`; stop it with
`docker compose -f apps/api/docker-compose.yml down`.

The API CI workflow runs unit, integration, and mutation tests, publishes the
API, and builds the Docker image on pushes and pull requests. Test counts,
coverage, and the Stryker report are included in the Actions job summary.

Running either test project with `dotnet test` collects code coverage.
The unit and integration test reports are written under `testresults/unit/` and
`testresults/integration/`, respectively. Each project writes coverage reports
in JSON, LCOV, OpenCover, and Cobertura formats; TeamCity service messages are
written to test output. The TRX test result is also kept in the corresponding
directory. Coverage files are overwritten on each run.

To run the tests, collect coverage, and publish the API before every commit,
enable the repository's pre-commit hook once per clone:

```sh
git config core.hooksPath .githooks
```

The hook blocks the commit if either command fails. Coverage is collected by
the test projects. The local hook does not enforce a coverage minimum because
Coverlet's `Threshold` in `Directory.Build.props` is `0`; CI enforces at least
50% unit-test line coverage and reports integration coverage without gating it.

The Stryker dashboard API key is read from `STRYKER_DASHBOARD_API_KEY`; do not
store it in the repository. Set it in your terminal or CI secrets, then run
mutation testing from the repository root:

```sh
cd apps/api
dotnet stryker --config-file ../../stryker-config.json --version "$(git branch --show-current)" --output ../../StrykerOutput
```

Stryker writes a Markdown summary under
`StrykerOutput/reports/mutation-report.md` in the repository root.
