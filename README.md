# Coffee Loyalty Card

A technical interview exercise for a coffee loyalty card. The C# domain library models stamp earning with a 60-second cooldown per card. `EarnStamp()` returns `Earned` or `CooldownActive`. The cooldown uses elapsed `TimeProvider` timestamps from the last successful stamp.

Every five valid stamps earn one free coffee. `StampCount` is the total number of valid stamps, `StampsTowardNextReward` is the progress from the remainder, and `AvailableRewardCount` is the reward balance.

The xUnit suite uses `FakeTimeProvider` for cooldown boundaries, repeated rejections, concurrent attempts, and card isolation.

## Build and test

Install a stable .NET 10 SDK. `global.json` accepts 10.0.100 and later .NET 10 SDK versions.

Run these commands from the repository root. GitHub Actions runs the same commands on pushes and pull requests.

```sh
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

Reward redemption is deferred to a later phase.

## AI usage

OpenAI Codex assisted with repository setup, CI configuration, stamp and reward rules, test-driven development, documentation, and local verification.
