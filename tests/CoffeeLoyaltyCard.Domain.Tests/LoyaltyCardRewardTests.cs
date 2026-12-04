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

    private static void EarnStamps(LoyaltyCard card, FakeTimeProvider clock, int count)
    {
        for (var index = 0; index < count; index++)
        {
            clock.Advance(StampInterval);
            Assert.Equal(EarnStampResult.Earned, card.EarnStamp());
        }
    }
}
