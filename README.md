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

## Mutation testing

Run these commands from the repository root to use the pinned Stryker.NET tool.

```sh
dotnet tool restore
cd tests/CoffeeLoyaltyCard.Domain.Tests
dotnet stryker --configuration Release --reporter progress --reporter json
```

The JSON report is written to `StrykerOutput/<timestamp>/reports/mutation-report.json` in the test project. The quality review killed 14 of 15 tested mutants (93.33%), including changes to the cooldown boundary, reward and remainder calculations, and reward redemption. Stryker skipped eight overlapping block removals and classified two candidates as compile errors.

The surviving mutation removes `checked` from the stamp increment. It changes overflow behavior at `int.MaxValue`, which takes more than two billion successful stamp operations to reach through the public model. The raw score includes this survivor.

## AI usage

OpenAI Codex assisted with repository setup, CI configuration, stamp and reward rules, test-driven development, documentation, and quality checks.
