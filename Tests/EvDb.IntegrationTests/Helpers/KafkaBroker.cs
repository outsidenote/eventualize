using Confluent.Kafka;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace EvDb.IntegrationTests.Helpers;

/// <summary>
/// Makes sure a Kafka broker answers on <see cref="BOOTSTRAP_SERVERS"/> before the Kafka tests run.
/// A broker that is already up (the CI service, or a local container) is used as is.
/// Otherwise a single-node broker is started once for the whole test run;
/// Testcontainers removes it when the test process exits.
/// </summary>
internal static class KafkaBroker
{
    public const string BOOTSTRAP_SERVERS = "localhost:9092";
    private const string IMAGE = "apache/kafka:latest";
    private static readonly TimeSpan PROBE_TIMEOUT = TimeSpan.FromSeconds(3);

    private static readonly Lazy<Task> _ensureRunning = new(StartIfMissingAsync);
#pragma warning disable S4487 // kept so the container lives as long as the test process
    private static IContainer? _container;
#pragma warning restore S4487

    public static Task EnsureRunningAsync() => _ensureRunning.Value;

    private static async Task StartIfMissingAsync()
    {
        if (await IsReachableAsync())
            return;

        _container = new ContainerBuilder(IMAGE)
            .WithPortBinding(9092, 9092)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("Kafka Server started"))
            .Build();
        await _container.StartAsync();

        if (!await IsReachableAsync())
            throw new InvalidOperationException(
                $"Started a Kafka container ({IMAGE}) but no broker answers on {BOOTSTRAP_SERVERS}.");
    }

    private static Task<bool> IsReachableAsync() => Task.Run(() =>
    {
        var config = new AdminClientConfig
        {
            BootstrapServers = BOOTSTRAP_SERVERS,
            SocketConnectionSetupTimeoutMs = (int)PROBE_TIMEOUT.TotalMilliseconds,
        };
        using var admin = new AdminClientBuilder(config)
            .SetLogHandler((_, _) => { }) // a missing broker is expected here: keep stderr quiet
            .Build();
        try
        {
            return admin.GetMetadata(PROBE_TIMEOUT).Brokers.Count > 0;
        }
        catch (KafkaException)
        {
            return false;
        }
    });
}
