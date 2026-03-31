using MauiFrame.Core.Abstractions;

namespace MauiFrame.Core.Tests.Fakes;

/// <summary>
/// In-memory navigation service for tests.
/// Records calls so you can assert navigation happened without Shell.
/// </summary>
public class FakeNavigationService : INavigationService
{
    public record NavigationCall(string Route, IDictionary<string, object>? Parameters);

    public List<NavigationCall> NavigationHistory { get; } = [];
    public int BackCallCount { get; private set; }
    public int RootCallCount { get; private set; }
    public string? CurrentRoute { get; set; } = "//home";

    public Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null, bool animate = true)
    {
        NavigationHistory.Add(new NavigationCall(route, parameters));
        CurrentRoute = route;
        return Task.CompletedTask;
    }

    public Task NavigateBackAsync(bool animate = true)
    {
        BackCallCount++;
        return Task.CompletedTask;
    }

    public Task NavigateBackAsync(IDictionary<string, object> parameters, bool animate = true)
    {
        BackCallCount++;
        return Task.CompletedTask;
    }

    public Task NavigateToRootAsync(bool animate = true)
    {
        RootCallCount++;
        CurrentRoute = "//";
        return Task.CompletedTask;
    }
}
