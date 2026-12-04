# Coffee Loyalty Card

An in-memory technical interview exercise in C# targeting .NET 10 LTS. The solution contains a domain class library and an xUnit test project.

## Build and test

Install a stable .NET 10 SDK. Run these commands from the repository root. GitHub Actions uses the same commands on pushes and pull requests.

```sh
dotnet restore
dotnet build --configuration Release --no-restore --warnaserror
dotnet test --configuration Release --no-build -p:CollectCoverage=true
```

## Rules and assumptions

- Each `LoyaltyCard` instance starts empty. The caller owns card identity and purchase validation and calls `EarnStamp()` once per qualifying purchase.
- The first stamp is accepted immediately. Each accepted purchase adds one stamp. A stamp is eligible once 60 seconds have elapsed since the last accepted stamp. Earlier attempts return `CooldownActive`.
- Each group of five accepted stamps earns one free coffee. Unused rewards accumulate without expiry, and extra stamps count toward the next reward.
- `RedeemReward()` consumes one available coffee, including during the stamp cooldown. It changes only the reward balance. An empty balance returns `NoRewardAvailable`. Both commands reject before writing to the card.

## Design and limits

The card stores accepted stamps and redeemed rewards. It derives the available balance and stamp progress from those counters, so each has a single source of truth. A private lock per card serializes commands and protects individual reads. Separate property reads can observe different operations under contention. State lives in the current process for the lifetime of the card instance.

Use `TimeProvider.System` for normal execution. The cooldown relies on monotonic timestamps from the supplied `TimeProvider`. Tests advance `FakeTimeProvider` explicitly and use a barrier to coordinate concurrent attempts.

## Verified results

| Local check | Result |
| --- | --- |
| Release build with SDK 10.0.201 | 0 warnings, 0 errors |
| xUnit | 30 passed |
| Coverlet domain line coverage | 100% (29/29) |
| Coverlet domain branch coverage | 100% (6/6) |
| Stryker.NET mutation score | 93.33% (14/15 tested mutants killed) |

Coverlet enforces both 100% thresholds and writes `coverage.cobertura.xml` to the test project's `TestResults` directory. The results above come from local runs.

Run mutation testing on demand from the repository root.

```sh
dotnet tool restore
cd tests/CoffeeLoyaltyCard.Domain.Tests
dotnet stryker --configuration Release --reporter progress --reporter json
```

The JSON report is under `StrykerOutput` in the test project. Tests caught changes to the cooldown boundary, stamp and reward calculations, and redemption. The score includes one surviving mutation that removes the checked increment. Its effect appears at integer overflow, after more than two billion successful stamp operations through the public model.

## AI use

OpenAI Codex scaffolded the solution and Git repository from the supplied requirements, wrote the domain code and xUnit tests in test-first cycles, and added the concurrency and CI checks. It ran the local build, tests, coverage, and mutation checks and prepared this README and the handoff review.
