// Ignore Spelling: Sql

namespace EvDb.Core.Tests;
using EvDb.UnitTests;
using System.Transactions;
using Xunit.Abstractions;

public abstract class StreamTxSopeBaseTests : BaseIntegrationTests
{
    public StreamTxSopeBaseTests(ITestOutputHelper output, StoreType storeType) :
        base(output, storeType)
    {
    }

    [Fact]
    public async Task Stream_Tx_Rollback()
    {

        var streamId = Steps.GenerateStreamId();
        using (var tx = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(3),
                                         TransactionScopeAsyncFlowOption.Enabled))
        {
            await StorageContext
                                .GivenLocalStreamWithPendingEvents(_storeType, TestingStreamStore, streamId: streamId)
                                .WhenStreamIsSavedAsync();
        } // rollback
        IEvDbSchoolStreamFactory factory = StorageContext.CreateFactory(_storeType, TestingStreamStore);
        var newStream = await factory.GetAsync(streamId);

        Assert.Equal(0, newStream.StoredOffset);
        Assert.All(newStream.Views.ToMetadata(), v => Assert.Equal(0, v.StoreOffset));
        Assert.All(newStream.Views.ToMetadata(), v => Assert.Equal(0, v.MemoryOffset));
    }

    [Fact]
    public async Task Stream_Tx_Commit()
    {
        IEvDbSchoolStream stream;
        var streamId = Steps.GenerateStreamId();
        using (var tx = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(3),
                                         TransactionScopeAsyncFlowOption.Enabled))
        {
            stream = await StorageContext
                                .GivenLocalStreamWithPendingEvents(_storeType, TestingStreamStore, streamId: streamId)
                                .WhenStreamIsSavedAsync();

            tx.Complete();
        }
        IEvDbSchoolStreamFactory factory = StorageContext.CreateFactory(_storeType, TestingStreamStore);
        var newStream = await factory.GetAsync(streamId);

        Assert.Equal(stream.StoredOffset, newStream.StoredOffset);
        Assert.All(newStream.Views.ToMetadata(), v => Assert.Equal(0, v.StoreOffset));
        Assert.All(newStream.Views.ToMetadata(), v => Assert.Equal(stream.StoredOffset, v.MemoryOffset));
    }

    /// <summary>
    /// Without a caller transaction, a save is still all-or-nothing: when the outbox write fails
    /// after the events insert, the events must roll back too.
    /// The failure is injected by an outbox transformer, which runs after the events insert.
    /// </summary>
    [Fact]
    public async Task Stream_Store_Is_Atomic_When_Outbox_Fails()
    {
        var streamId = Steps.GenerateStreamId();
        IEvDbSchoolStreamFactory failingFactory =
            StorageContext.CreateFactory(_storeType, TestingStreamStore, new FailingOutboxTransformer());
        IEvDbSchoolStream stream = await failingFactory.Create(streamId).WhenAddingPendingEvents();

        Exception ex = await Assert.ThrowsAnyAsync<Exception>(() => stream.StoreAsync());
        Assert.Contains(ex.WithInnerExceptions(), e => e is InjectedOutboxFailureException);

        IEvDbSchoolStreamFactory factory = StorageContext.CreateFactory(_storeType, TestingStreamStore);
        var newStream = await factory.GetAsync(streamId);
        Assert.Equal(0, newStream.StoredOffset); // no events survived the failed save
    }

    /// <summary>
    /// A save inside a caller transaction that has already timed out must fail promptly.
    /// Retrying to open a connection can never succeed once the ambient transaction is aborted.
    /// </summary>
    [Fact]
    public async Task Stream_Store_In_TimedOut_Tx_Fails_Fast()
    {
        var streamId = Steps.GenerateStreamId();
        IEvDbSchoolStream stream = await StorageContext
                            .GivenLocalStreamWithPendingEvents(_storeType, TestingStreamStore, streamId: streamId);

        using var tx = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromMilliseconds(50),
                                            TransactionScopeAsyncFlowOption.Enabled);
        Transaction ambient = Transaction.Current!;
        DateTime deadline = DateTime.UtcNow.AddSeconds(5);
        while (ambient.TransactionInformation.Status == TransactionStatus.Active && DateTime.UtcNow < deadline)
            await Task.Delay(20);
        Assert.Equal(TransactionStatus.Aborted, ambient.TransactionInformation.Status);

        Task store = stream.StoreAsync();
        Task first = await Task.WhenAny(store, Task.Delay(TimeSpan.FromSeconds(10)));
        Assert.True(first == store, "StoreAsync kept retrying inside an aborted transaction");

        Exception ex = await Assert.ThrowsAnyAsync<Exception>(() => store);
        _output.WriteLine($"Failed fast with {ex.GetType().FullName}: {ex.Message}");
    }

    private sealed class InjectedOutboxFailureException() : Exception("Injected outbox failure (test)");

    private sealed class FailingOutboxTransformer : IEvDbOutboxTransformer
    {
        public byte[] Transform(EvDbChannelName channel, string messageType, string originalEventType, byte[] payload) =>
            throw new InjectedOutboxFailureException();
    }
}

internal static class ExceptionChainExtensions
{
    public static IEnumerable<Exception> WithInnerExceptions(this Exception exception)
    {
        for (Exception? e = exception; e is not null; e = e.InnerException)
            yield return e;
    }
}