using Microsoft.Extensions.Time.Testing;

namespace CoffeeLoyaltyCard.Domain.Tests;

public class LoyaltyCardTests
{
    [Fact]
    public void EarnStamp_AddsOneStampToAnEmptyCard()
    {
        var card = new LoyaltyCard(new FakeTimeProvider());

        Assert.Equal(0, card.StampCount);

        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        Assert.Equal(1, card.StampCount);
    }

    [Theory]
    [InlineData(0, EarnStampResult.CooldownActive, 1)]
    [InlineData(30_000, EarnStampResult.CooldownActive, 1)]
    [InlineData(59_999, EarnStampResult.CooldownActive, 1)]
    [InlineData(60_000, EarnStampResult.Earned, 2)]
    [InlineData(60_001, EarnStampResult.Earned, 2)]
    public void EarnStamp_EnforcesCooldownAtBoundary(
        int elapsedMilliseconds, EarnStampResult expectedResult, int expectedStampCount)
    {
        var clock = new FakeTimeProvider(DateTimeOffset.MinValue);
        var card = new LoyaltyCard(clock);
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());

        clock.Advance(TimeSpan.FromMilliseconds(elapsedMilliseconds));

        Assert.Equal(expectedResult, card.EarnStamp());
        Assert.Equal(expectedStampCount, card.StampCount);
    }

    [Fact]
    public void EarnStamp_MeasuresCooldownFromTheLastSuccessfulStamp()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());

        clock.Advance(TimeSpan.FromSeconds(30));
        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());
        Assert.Equal(1, card.StampCount);

        clock.Advance(TimeSpan.FromSeconds(29));
        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());
        Assert.Equal(1, card.StampCount);

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());
        Assert.Equal(2, card.StampCount);
    }

    [Fact]
    public void EarnStamp_TracksCooldownSeparatelyForEachCard()
    {
        var clock = new FakeTimeProvider();
        var firstCard = new LoyaltyCard(clock);
        var secondCard = new LoyaltyCard(clock);
        Assert.Equal(EarnStampResult.Earned, firstCard.EarnStamp());
        Assert.Equal(0, secondCard.StampCount);

        clock.Advance(TimeSpan.FromSeconds(30));
        Assert.Equal(EarnStampResult.Earned, secondCard.EarnStamp());

        clock.Advance(TimeSpan.FromSeconds(30));
        Assert.Equal(EarnStampResult.Earned, firstCard.EarnStamp());
        Assert.Equal(EarnStampResult.CooldownActive, secondCard.EarnStamp());
        Assert.Equal(2, firstCard.StampCount);
        Assert.Equal(1, secondCard.StampCount);
    }

    [Fact]
    public async Task EarnStamp_AllowsOnlyOneConcurrentAttemptOnTheSameCard()
    {
        var card = new LoyaltyCard(new FakeTimeProvider());
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task<EarnStampResult> AttemptAsync()
        {
            await start.Task;
            return card.EarnStamp();
        }

        var firstAttempt = AttemptAsync();
        var secondAttempt = AttemptAsync();
        start.SetResult();
        var results = await Task.WhenAll(firstAttempt, secondAttempt);

        Assert.Contains(EarnStampResult.Earned, results);
        Assert.Contains(EarnStampResult.CooldownActive, results);
        Assert.Equal(1, card.StampCount);
    }

    [Fact]
    public void EarnStamp_UsesElapsedTimestampsWithoutReadingTheWallClock()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(new TimestampOnlyTimeProvider(clock));
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());

        clock.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
    }

    private sealed class TimestampOnlyTimeProvider(FakeTimeProvider clock) : TimeProvider
    {
        public override long GetTimestamp() => clock.GetTimestamp();

        public override long TimestampFrequency => clock.TimestampFrequency;

        public override DateTimeOffset GetUtcNow() =>
            throw new InvalidOperationException("Cooldown must use elapsed timestamps.");
    }
}
