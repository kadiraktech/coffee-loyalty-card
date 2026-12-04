# Coffee Loyalty Card

A technical interview exercise for a coffee loyalty card. The C# domain library models stamp earning with a 60-second cooldown per card. `EarnStamp()` returns `Earned` or `CooldownActive`. The cooldown uses elapsed `TimeProvider` timestamps from the last successful stamp.

Every five valid stamps earn one free coffee. `StampCount` is the total number of valid stamps, `StampsTowardNextReward` is the remainder after counting full groups of five, and `AvailableRewardCount` counts unused rewards.

`RedeemReward()` consumes one free coffee and returns `Redeemed` or `NoRewardAvailable`. Unused rewards accumulate indefinitely. A successful `EarnStamp()` is the only operation that updates stamp progress and starts a cooldown.

The xUnit suite uses `FakeTimeProvider` to cover cooldown and reward boundaries, repeated rejections, concurrent attempts, card isolation, and redemption after long periods.

## Build and test

Install a stable .NET 10 SDK. `global.json` accepts 10.0.100 and later .NET 10 SDK versions.

Run these commands from the repository root. GitHub Actions runs the same commands on pushes and pull requests.

```sh
dotnet restore
dotnet build --configuration Release --no-restore --warnaserror
dotnet test --configuration Release --no-build -p:CollectCoverage=true
```

Coverlet measures only `CoffeeLoyaltyCard.Domain`, requires 100% line and branch coverage, and writes `coverage.cobertura.xml` to the test project's `TestResults` directory.

## AI usage

OpenAI Codex assisted with repository setup, CI configuration, stamp and reward rules, test-driven development, documentation, and local verification.
