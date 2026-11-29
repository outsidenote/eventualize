using System.Runtime.CompilerServices;

namespace EvDb.Core.Tests;

internal static class TestAssemblyInitializer
{
    /// <summary>
    /// Tests build their own hosts and configurations and never dispose them. Every JSON file loaded
    /// with reload-on-change (the host builder default) keeps a FileSystemWatcher, and on Linux each
    /// one holds an inotify instance. GitHub runners allow 128 per user; past that, tests fail with
    /// "The configured user limit (128) on the number of inotify instances has been reached".
    /// With this variable, PhysicalFileProvider polls instead and uses no inotify instance.
    /// </summary>
#pragma warning disable CA2255 // ModuleInitializer in a library: this is a test assembly, and it must run before any host is built
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void UsePollingFileWatchers() =>
        Environment.SetEnvironmentVariable("DOTNET_USE_POLLING_FILE_WATCHER", "true");
}
