using MauiFrame.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Messaging;

/// <summary>
/// Fallback toast service that logs the message but does not display a UI toast.
/// Used when CommunityToolkit.Maui is not registered.
/// Replace at registration time with MauiToastService (which wraps CommunityToolkit Toast)
/// once your MAUI app has UseMauiCommunityToolkit() in its builder.
/// </summary>
public sealed class NoOpToastService : IToastService
{
    private readonly ILogger<NoOpToastService> _logger;

    public NoOpToastService(ILogger<NoOpToastService> logger)
        => _logger = logger;

    public Task ShowAsync(string message, ToastDuration duration = ToastDuration.Short)
    {
        _logger.LogInformation("[Toast] {Message}", message);
        return Task.CompletedTask;
    }
}
