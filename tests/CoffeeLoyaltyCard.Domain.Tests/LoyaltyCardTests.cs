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
}
