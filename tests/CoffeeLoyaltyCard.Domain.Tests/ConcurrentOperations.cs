namespace CoffeeLoyaltyCard.Domain.Tests;

internal static class ConcurrentOperations
{
    public static async Task<(TFirst First, TSecond Second)> RunTogetherAsync<TFirst, TSecond>(
        Func<TFirst> first, Func<TSecond> second)
    {
        using var start = new Barrier(participantCount: 2);

        Task<T> StartWorker<T>(Func<T> operation) => Task.Factory.StartNew(
            () =>
            {
                start.SignalAndWait();
                return operation();
            },
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);

        var firstWorker = StartWorker(first);
        var secondWorker = StartWorker(second);
        await Task.WhenAll(firstWorker, secondWorker);

        return (await firstWorker, await secondWorker);
    }
}
