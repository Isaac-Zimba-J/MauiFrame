using MauiFrame.Core.Abstractions;

namespace MauiFrame.Sample.Platform;

/// <summary>
/// Real IMainThreadDispatcher for a MAUI app.
/// Delegates to MainThread.InvokeOnMainThreadAsync.
/// Register in MauiProgram.cs:
///   builder.Services.AddSingleton&lt;IMainThreadDispatcher, MauiMainThreadDispatcher&gt;();
/// </summary>
public sealed class MauiMainThreadDispatcher : IMainThreadDispatcher
{
    public Task InvokeOnMainThreadAsync(Func<Task> action)
        => MainThread.InvokeOnMainThreadAsync(action);

    public Task<T> InvokeOnMainThreadAsync<T>(Func<Task<T>> action)
        => MainThread.InvokeOnMainThreadAsync(action);
}
