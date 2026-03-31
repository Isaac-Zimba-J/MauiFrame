using Microsoft.Extensions.Logging;

namespace MauiFrame.Core.Tests.Fakes;

/// <summary>
/// No-op logger for tests. Microsoft.Extensions.Logging.Abstractions is available 
/// via FrameworkReference so we can use ILogger directly. This is a simple concrete impl.
/// </summary>
public sealed class NullLogger : ILogger
{
    public static readonly NullLogger Instance = new();
    private NullLogger() { }
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => NullDisposable.Instance;
    public bool IsEnabled(LogLevel logLevel) => false;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) { }

    private sealed class NullDisposable : IDisposable
    {
        public static readonly NullDisposable Instance = new();
        public void Dispose() { }
    }
}
