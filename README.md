# Coffee Loyalty Card

A technical interview exercise for a coffee loyalty card. This initial commit sets up a C# domain library and an xUnit test project. The smoke test loads the domain assembly and checks its target framework.

## Build and test

Install a stable .NET 10 SDK. `global.json` accepts 10.0.100 and later .NET 10 SDK versions.

Run these commands from the repository root. GitHub Actions runs the same commands on pushes and pull requests.

```sh
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

The loyalty rules, their tests, and domain coverage and mutation testing are deferred until implementation.

## AI usage

OpenAI Codex assisted with repository setup, the smoke test, CI configuration, documentation, and local verification.
