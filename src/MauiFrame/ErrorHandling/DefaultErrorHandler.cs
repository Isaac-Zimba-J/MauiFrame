using MauiFrame.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MauiFrame.ErrorHandling;

/// <summary>
/// Default IErrorHandler — logs the exception and returns false,
/// meaning BaseViewModel will set HasError and optionally show an alert.
///
/// Replace this with a Sentry, AppCenter, or Firebase handler via DI:
///   options.ErrorHandlerType = typeof(SentryErrorHandler);
///
/// To silently handle specific exceptions (e.g. network timeouts), return true.
/// </summary>
public sealed class DefaultErrorHandler : IErrorHandler
{
    private readonly ILogger<DefaultErrorHandler> _logger;

    public DefaultErrorHandler(ILogger<DefaultErrorHandler> logger)
        => _logger = logger;

    public Task<bool> HandleAsync(
        Exception exception,
        string? context = null,
        CancellationToken cancellationToken = default)
    {
        // Log at Error level — this is the catch-all for unhandled exceptions
        _logger.LogError(exception,
            "Unhandled exception in [{Context}]: {Message}",
            context ?? "unknown",
            exception.Message);

        // Return false: let BaseViewModel manage the UI error state
        return Task.FromResult(false);
    }
}
