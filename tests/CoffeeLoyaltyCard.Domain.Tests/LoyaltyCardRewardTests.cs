using Microsoft.Extensions.Time.Testing;

namespace CoffeeLoyaltyCard.Domain.Tests;

public class LoyaltyCardRewardTests
{
    private static readonly TimeSpan StampInterval = TimeSpan.FromSeconds(60);

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(4, 0, 4)]
    [InlineData(5, 1, 0)]
    [InlineData(6, 1, 1)]
    [InlineData(9, 1, 4)]
    [InlineData(10, 2, 0)]
    [InlineData(15, 3, 0)]
    public void EarnStamp_GrantsOneRewardForEachGroupOfFiveValidStamps(
        int stampCount, int expectedRewards, int expectedProgress)
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);

        EarnStamps(card, clock, stampCount);

        Assert.Equal(stampCount, card.StampCount);
        Assert.Equal(expectedRewards, card.AvailableRewardCount);
        Assert.Equal(expectedProgress, card.StampsTowardNextReward);
    }

    [Fact]
    public void EarnStamp_ARejectedFifthAttemptDoesNotGrantAReward()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        EarnStamps(card, clock, 4);

        clock.Advance(TimeSpan.FromMilliseconds(59_999));

        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());
        Assert.Equal(4, card.StampCount);
        Assert.Equal(0, card.AvailableRewardCount);
        Assert.Equal(4, card.StampsTowardNextReward);

        clock.Advance(TimeSpan.FromMilliseconds(1));

        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        Assert.Equal(1, card.AvailableRewardCount);
        Assert.Equal(0, card.StampsTowardNextReward);
    }

    [Fact]
    public void RedeemReward_RejectsAnEmptyCard()
    {
        var card = new LoyaltyCard(new FakeTimeProvider());

        Assert.Equal(RedeemRewardResult.NoRewardAvailable, card.RedeemReward());
        Assert.Equal(0, card.AvailableRewardCount);
        Assert.Equal(0, card.StampCount);
        Assert.Equal(0, card.StampsTowardNextReward);
        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
    }

    [Fact]
    public void RedeemReward_ConsumesOneRewardAtATimeAndKeepsStampProgress()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        EarnStamps(card, clock, 11);
        Assert.Equal(2, card.AvailableRewardCount);

        Assert.Equal(RedeemRewardResult.Redeemed, card.RedeemReward());
        Assert.Equal(1, card.AvailableRewardCount);
        Assert.Equal(RedeemRewardResult.Redeemed, card.RedeemReward());
        Assert.Equal(0, card.AvailableRewardCount);
        Assert.Equal(RedeemRewardResult.NoRewardAvailable, card.RedeemReward());
        Assert.Equal(0, card.AvailableRewardCount);
        Assert.Equal(11, card.StampCount);
        Assert.Equal(1, card.StampsTowardNextReward);

        EarnStamps(card, clock, 4);

        Assert.Equal(15, card.StampCount);
        Assert.Equal(1, card.AvailableRewardCount);
        Assert.Equal(0, card.StampsTowardNextReward);
    }

    [Theory]
    [InlineData(4, RedeemRewardResult.NoRewardAvailable)]
    [InlineData(5, RedeemRewardResult.Redeemed)]
    public void RedeemReward_DoesNotChangeStampCooldown(int stampCount, RedeemRewardResult expectedResult)
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        EarnStamps(card, clock, stampCount);

        clock.Advance(TimeSpan.FromSeconds(30));

        Assert.Equal(expectedResult, card.RedeemReward());
        Assert.Equal(EarnStampResult.CooldownActive, card.EarnStamp());
        Assert.Equal(stampCount, card.StampCount);

        clock.Advance(TimeSpan.FromSeconds(30));

        Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        Assert.Equal(stampCount + 1, card.StampCount);
    }

    [Fact]
    public void RedeemReward_RemainsAvailableAfterYears()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        EarnStamps(card, clock, 5);

        clock.Advance(TimeSpan.FromDays(3_650));

        Assert.Equal(1, card.AvailableRewardCount);
        Assert.Equal(RedeemRewardResult.Redeemed, card.RedeemReward());
        Assert.Equal(0, card.AvailableRewardCount);
    }

    [Fact]
    public async Task RedeemReward_AllowsOnlyOneConcurrentUseOfTheLastReward()
    {
        var clock = new FakeTimeProvider();
        var card = new LoyaltyCard(clock);
        EarnStamps(card, clock, 5);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task<RedeemRewardResult> AttemptAsync()
        {
            await start.Task;
            return card.RedeemReward();
        }

        var firstAttempt = AttemptAsync();
        var secondAttempt = AttemptAsync();
        start.SetResult();
        var results = await Task.WhenAll(firstAttempt, secondAttempt);

        Assert.Contains(RedeemRewardResult.Redeemed, results);
        Assert.Contains(RedeemRewardResult.NoRewardAvailable, results);
        Assert.Equal(0, card.AvailableRewardCount);
    }

    private static void EarnStamps(LoyaltyCard card, FakeTimeProvider clock, int count)
    {
        for (var index = 0; index < count; index++)
        {
            clock.Advance(StampInterval);
            Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        }
    }
}
