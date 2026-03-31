using MauiFrame.Core.Abstractions;
using MauiFrame.Core.Configuration;
using MauiFrame.Core.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Core.Tests.Fakes;

/// <summary>
/// Minimal concrete ViewModel used to exercise BaseViewModel behaviour in tests.
/// Exposes protected members and tracks lifecycle call counts.
/// </summary>
public class TestViewModel : BaseViewModel
{
    public int InitializeCallCount { get; private set; }
    public int RefreshCallCount { get; private set; }

    public Func<CancellationToken, Task>? InitializeOperation { get; set; }
    public Func<CancellationToken, Task>? RefreshOperation { get; set; }

    public TestViewModel(
        ILogger logger,
        IMessageService messageService,
        IErrorHandler errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options) { }

    protected override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        InitializeCallCount++;
        if (InitializeOperation is not null)
            await InitializeOperation(cancellationToken);
    }

    protected override async Task RefreshAsync(CancellationToken cancellationToken)
    {
        RefreshCallCount++;
        if (RefreshOperation is not null)
            await RefreshOperation(cancellationToken);
    }

    // Expose for direct testing
    public Task RunSafely(
        Func<CancellationToken, Task> operation,
        bool? showErrorToUser = null,
        CancellationToken cancellationToken = default)
        => ExecuteSafelyAsync(operation, showErrorToUser, cancellationToken);

    public Task<T?> RunSafely<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
        => ExecuteSafelyAsync(operation, cancellationToken: cancellationToken);
}
