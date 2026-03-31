using MauiFrame.Core.Abstractions;

namespace MauiFrame.Core.Tests.Fakes;

/// <summary>
/// Configurable error handler for tests.
/// Set Handled = true to simulate a handler that suppresses UI error state.
/// </summary>
public class FakeErrorHandler : IErrorHandler
{
    public record HandleCall(Exception Exception, string? Context);

    public List<HandleCall> Calls { get; } = [];

    /// <summary>Return value of HandleAsync. Default: false (not handled).</summary>
    public bool Handled { get; set; } = false;

    public Task<bool> HandleAsync(Exception exception, string? context = null, CancellationToken cancellationToken = default)
    {
        Calls.Add(new HandleCall(exception, context));
        return Task.FromResult(Handled);
    }
}
