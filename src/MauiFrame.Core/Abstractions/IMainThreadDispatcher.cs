namespace MauiFrame.Core.Abstractions;

/// <summary>
/// Abstracts MainThread.InvokeOnMainThreadAsync so that navigation and messaging
/// services can marshal calls to the UI thread without referencing Microsoft.Maui directly.
/// 
/// In a MAUI app, register the provided MauiMainThreadDispatcher.
/// In tests, register the DirectDispatcher which runs inline.
/// </summary>
public interface IMainThreadDispatcher
{
    Task InvokeOnMainThreadAsync(Func<Task> action);
    Task<T> InvokeOnMainThreadAsync<T>(Func<Task<T>> action);
}
