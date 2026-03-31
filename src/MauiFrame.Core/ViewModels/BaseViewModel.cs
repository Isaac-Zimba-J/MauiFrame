using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MauiFrame.Core.Abstractions;
using MauiFrame.Core.Configuration;
using MauiFrame.Core.Commands;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Core.ViewModels;

/// <summary>
/// Base class for all ViewModels in a MauiFrame application.
///
/// Provides:
///   • Observable state  (IsBusy, HasError, ErrorMessage, Title)
///   • Safe async execution with automatic cancellation, error handling, busy state
///   • Page lifecycle integration (OnAppearingAsync / OnDisappearingAsync)
///   • One-time initialization vs. per-appearance refresh pattern
///   • Centralized error pipeline via IErrorHandler
///   • User notification via IMessageService
///
/// Usage:
///   1. Inherit from BaseViewModel
///   2. Override InitializeAsync() for one-time data load
///   3. Override RefreshAsync()    for re-entry refresh
///   4. Wrap all commands in ExecuteSafelyAsync()
/// </summary>
public abstract class BaseViewModel : IViewModelBase, INotifyPropertyChanged, INotifyPropertyChanging
{
    // ── INotifyPropertyChanged / INotifyPropertyChanging ──────────────────────

    public event PropertyChangedEventHandler?  PropertyChanged;
    public event PropertyChangingEventHandler? PropertyChanging;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected void OnPropertyChanging([CallerMemberName] string? propertyName = null)
        => PropertyChanging?.Invoke(this, new PropertyChangingEventArgs(propertyName));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        OnPropertyChanging(propertyName);
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    // ── Dependencies ──────────────────────────────────────────────────────────

    protected readonly ILogger            Logger;
    protected readonly IMessageService    MessageService;
    protected readonly IErrorHandler      ErrorHandler;
    protected readonly MauiFrameCoreOptions Options;

    // ── Observable State ──────────────────────────────────────────────────────

    private bool    _isBusy;
    private bool    _hasError;
    private string? _errorMessage;
    private string  _title = string.Empty;

    public bool IsBusy
    {
        get => _isBusy;
        protected set { if (SetProperty(ref _isBusy, value)) OnPropertyChanged(nameof(IsNotBusy)); }
    }

    public bool HasError
    {
        get => _hasError;
        protected set { if (SetProperty(ref _hasError, value)) OnPropertyChanged(nameof(IsNotBusy)); }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        protected set => SetProperty(ref _errorMessage, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public bool IsNotBusy => !IsBusy && !HasError;

    // ── Commands ──────────────────────────────────────────────────────────────

    public ICommand RetryCommand { get; }

    // ── Lifecycle State ───────────────────────────────────────────────────────

    // _lifecycleCts is the source of truth for the current page session token.
    // It is created fresh in OnAppearingAsync and cancelled in OnDisappearingAsync.
    private CancellationTokenSource? _lifecycleCts;
    private bool _isInitialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    /// <summary>
    /// The current page-scoped cancellation token.
    /// Valid between OnAppearingAsync and OnDisappearingAsync.
    /// Returns CancellationToken.None when the page is not visible.
    /// </summary>
    protected CancellationToken LifecycleToken => _lifecycleCts?.Token ?? CancellationToken.None;

    // ── Constructor ───────────────────────────────────────────────────────────

    protected BaseViewModel(
        ILogger               logger,
        IMessageService       messageService,
        IErrorHandler         errorHandler,
        MauiFrameCoreOptions  options)
    {
        Logger         = logger         ?? throw new ArgumentNullException(nameof(logger));
        MessageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
        ErrorHandler   = errorHandler   ?? throw new ArgumentNullException(nameof(errorHandler));
        Options        = options        ?? throw new ArgumentNullException(nameof(options));

        RetryCommand = new AsyncRelayCommand(RetryAsync);
    }

    // ── Lifecycle ─────────────────────────────────────────────────────────────

    /// <inheritdoc />
    public virtual async Task OnAppearingAsync(CancellationToken cancellationToken = default)
    {
        // Renew first — any in-flight operation from a previous appearance is cancelled
        // and a fresh token is created before any await below.
        RenewLifecycleToken(cancellationToken);

        if (Options.InitializeOnce && _isInitialized)
        {
            await ExecuteSafelyAsync(RefreshAsync);
            return;
        }

        // Lock prevents duplicate initialization if OnAppearingAsync is called
        // concurrently (rare but possible with rapid navigation).
        await _initLock.WaitAsync(LifecycleToken);
        try
        {
            if (Options.InitializeOnce && _isInitialized)
            {
                await ExecuteSafelyAsync(RefreshAsync);
                return;
            }

            await ExecuteSafelyAsync(InitializeAsync);
            // Only mark as initialized if InitializeAsync completed without error.
            // If HasError is true, the next OnAppearingAsync will retry initialization
            // so the user can recover via pull-to-refresh or the Retry button.
            if (!HasError)
                _isInitialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <inheritdoc />
    public virtual Task OnDisappearingAsync()
    {
        // Cancel and discard the lifecycle token — all linked ExecuteSafelyAsync
        // operations will receive OperationCanceledException, which is swallowed silently.
        _lifecycleCts?.Cancel();
        _lifecycleCts?.Dispose();
        _lifecycleCts = null;
        return Task.CompletedTask;
    }

    // ── Override Points ───────────────────────────────────────────────────────

    /// <summary>
    /// Called once on first appearance (or every appearance if InitializeOnce = false).
    /// Override to load initial data, set up subscriptions, etc.
    /// </summary>
    protected virtual Task InitializeAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    /// <summary>
    /// Called on every subsequent appearance after the first.
    /// Override to refresh data that may have changed while on a child page.
    /// </summary>
    protected virtual Task RefreshAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    // ── Safe Execution ────────────────────────────────────────────────────────

    /// <summary>
    /// The primary execution wrapper for all async ViewModel operations.
    ///
    /// Guarantees:
    ///   • IsBusy = true for the duration, false in finally
    ///   • HasError / ErrorMessage cleared at entry, set on unhandled exception
    ///   • OperationCanceledException swallowed silently (cancellation ≠ error)
    ///   • All other exceptions flow through IErrorHandler
    ///   • Re-entrant calls return immediately (no queuing, no stacking)
    ///   • The supplied CancellationToken is linked with the lifecycle token
    /// </summary>
    protected async Task ExecuteSafelyAsync(
        Func<CancellationToken, Task> operation,
        bool?             showErrorToUser  = null,
        CancellationToken cancellationToken = default)
    {
        if (IsBusy)
        {
            Logger.LogDebug("[{VM}] Skipped — already busy", GetType().Name);
            return;
        }

        // Link caller token + lifecycle token so either cancels the operation.
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, LifecycleToken);

        IsBusy        = true;
        HasError      = false;
        ErrorMessage  = null;

        try
        {
            await operation(linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException oce)
        {
            if (Options.LogCancellations)
                Logger.LogDebug(oce, "[{VM}] Operation cancelled", GetType().Name);
            // Intentionally not setting HasError — cancellation is a clean exit.
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[{VM}] Unhandled exception in ExecuteSafelyAsync", GetType().Name);

            var handled = await ErrorHandler
                .HandleAsync(ex, GetType().Name, linked.Token)
                .ConfigureAwait(false);

            if (!handled)
            {
                ErrorMessage = ex.Message;
                HasError     = true;

                if (showErrorToUser ?? Options.ShowErrorsToUser)
                {
                    await MessageService
                        .ShowAlertAsync(Options.DefaultErrorTitle, ex.Message)
                        .ConfigureAwait(false);
                }
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Overload that returns a value.
    /// Returns default(T) if the operation fails or is cancelled.
    /// </summary>
    protected async Task<T?> ExecuteSafelyAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        bool?             showErrorToUser  = null,
        CancellationToken cancellationToken = default)
    {
        T? result = default;
        await ExecuteSafelyAsync(
            async ct => { result = await operation(ct).ConfigureAwait(false); },
            showErrorToUser,
            cancellationToken);
        return result;
    }

    /// <summary>
    /// Convenience overload — operation does not need the CancellationToken.
    /// </summary>
    protected Task ExecuteSafelyAsync(
        Func<Task>        operation,
        bool?             showErrorToUser  = null,
        CancellationToken cancellationToken = default)
        => ExecuteSafelyAsync(_ => operation(), showErrorToUser, cancellationToken);

    // ── Built-in Commands ─────────────────────────────────────────────────────

    /// <summary>
    /// Resets the initialized flag and re-runs OnAppearingAsync with a fresh token.
    /// Bind to a "Retry" button shown when HasError is true.
    ///
    /// FIX NOTE: deliberately passes CancellationToken.None — not LifecycleToken.
    /// Passing LifecycleToken would capture the current token, which RenewLifecycleToken
    /// inside OnAppearingAsync cancels before the await chain runs, causing a spurious
    /// OperationCanceledException in _initLock.WaitAsync.
    /// </summary>
    public async Task RetryAsync()
    {
        _isInitialized = false;
        await OnAppearingAsync(CancellationToken.None);
    }

    // ── Private Helpers ───────────────────────────────────────────────────────

    private void RenewLifecycleToken(CancellationToken externalToken)
    {
        // Cancel any previous session before creating the new one.
        _lifecycleCts?.Cancel();
        _lifecycleCts?.Dispose();

        _lifecycleCts = externalToken == CancellationToken.None
            ? new CancellationTokenSource()
            : CancellationTokenSource.CreateLinkedTokenSource(externalToken);
    }
}
