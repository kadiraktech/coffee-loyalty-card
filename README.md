# Coffee Loyalty Card

A technical interview exercise for a coffee loyalty card. The C# domain library models stamp earning with a 60-second cooldown per card. `EarnStamp()` returns `Earned` or `CooldownActive`. The cooldown uses elapsed `TimeProvider` timestamps from the last successful stamp.

The xUnit suite uses `FakeTimeProvider` for cooldown boundaries, repeated rejections, concurrent attempts, and card isolation.

## Build and test

Install a stable .NET 10 SDK. `global.json` accepts 10.0.100 and later .NET 10 SDK versions.

Run these commands from the repository root. GitHub Actions runs the same commands on pushes and pull requests.

```sh
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

Reward earning and redemption are deferred to a later phase.

## AI usage

OpenAI Codex assisted with repository setup, CI configuration, stamp earning, test-driven development, documentation, and local verification.
