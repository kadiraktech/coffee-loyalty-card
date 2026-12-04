namespace CoffeeLoyaltyCard.Domain;

public sealed class LoyaltyCard
{
    public LoyaltyCard(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
    }

    public int StampCount { get; private set; }

    public EarnStampResult EarnStamp()
    {
        StampCount = checked(StampCount + 1);
        return EarnStampResult.Earned;
    }
}
