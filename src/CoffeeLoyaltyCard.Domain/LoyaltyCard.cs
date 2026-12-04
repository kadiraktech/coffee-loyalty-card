namespace CoffeeLoyaltyCard.Domain;

public sealed class LoyaltyCard
{
    private const int StampsPerReward = 5;
    private static readonly TimeSpan StampCooldown = TimeSpan.FromSeconds(60);

    private readonly Lock _gate = new();
    private readonly TimeProvider _timeProvider;
    private int _stampCount;
    private int _redeemedRewardCount;
    private long? _lastSuccessfulStampTimestamp;

    public LoyaltyCard(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _timeProvider = timeProvider;
    }

    public int StampCount
    {
        get
        {
            lock (_gate)
            {
                return _stampCount;
            }
        }
    }

    public int AvailableRewardCount
    {
        get
        {
            lock (_gate)
            {
                return EarnedRewardCount - _redeemedRewardCount;
            }
        }
    }

    public int StampsTowardNextReward => StampCount % StampsPerReward;

    public EarnStampResult EarnStamp()
    {
        lock (_gate)
        {
            var now = _timeProvider.GetTimestamp();
            if (_lastSuccessfulStampTimestamp is long lastTimestamp &&
                _timeProvider.GetElapsedTime(lastTimestamp, now) < StampCooldown)
            {
                return EarnStampResult.CooldownActive;
            }

            _stampCount = checked(_stampCount + 1);
            _lastSuccessfulStampTimestamp = now;
            return EarnStampResult.Earned;
        }
    }

    public RedeemRewardResult RedeemReward()
    {
        lock (_gate)
        {
            if (_redeemedRewardCount == EarnedRewardCount)
            {
                return RedeemRewardResult.NoRewardAvailable;
            }

            _redeemedRewardCount++;
            return RedeemRewardResult.Redeemed;
        }
    }

    private int EarnedRewardCount => _stampCount / StampsPerReward;
}
