using MauiFrame.Core.Abstractions;

namespace MauiFrame.Dispatching;

/// <summary>
/// IMainThreadDispatcher that runs actions directly on the calling thread.
/// Used in non-MAUI contexts: tests, background services, console utilities.
/// In a MAUI app, register MauiMainThreadDispatcher instead.
/// </summary>
public sealed class DirectMainThreadDispatcher : IMainThreadDispatcher
{
    public Task InvokeOnMainThreadAsync(Func<Task> action) => action();
    public Task<T> InvokeOnMainThreadAsync<T>(Func<Task<T>> action) => action();
}
