using MauiFrame.Core.Configuration;
using MauiFrame.Core.Tests.Fakes;

/// <summary>
/// Self-contained test runner — no NuGet test framework required.
/// Exercises all BaseViewModel behaviour and reports pass/fail counts.
/// </summary>
internal static class TestRunner
{
    private static int _passed;
    private static int _failed;
    private static readonly List<string> _failures = [];

    static async Task Main()
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("  MauiFrame.Core — BaseViewModel Tests");
        Console.WriteLine("===========================================\n");

        // ── Lifecycle ─────────────────────────────────────────────────────────

        await Run("OnAppearing (first) → calls InitializeAsync once",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                Eq(1, vm.InitializeCallCount, "InitializeCallCount");
                Eq(0, vm.RefreshCallCount,    "RefreshCallCount");
            });

        await Run("OnAppearing (second, InitializeOnce=true) → calls RefreshAsync",
            async () =>
            {
                var (vm, _, _) = Make(new MauiFrameCoreOptions { InitializeOnce = true });
                await vm.OnAppearingAsync();
                await vm.OnAppearingAsync();
                Eq(1, vm.InitializeCallCount, "InitializeCallCount");
                Eq(1, vm.RefreshCallCount,    "RefreshCallCount");
            });

        await Run("OnAppearing (second, InitializeOnce=false) → re-runs InitializeAsync",
            async () =>
            {
                var (vm, _, _) = Make(new MauiFrameCoreOptions { InitializeOnce = false });
                await vm.OnAppearingAsync();
                await vm.OnAppearingAsync();
                Eq(2, vm.InitializeCallCount, "InitializeCallCount");
                Eq(0, vm.RefreshCallCount,    "RefreshCallCount");
            });

        await Run("OnDisappearingAsync → cancels lifecycle token mid-operation",
            async () =>
            {
                var (vm, _, _) = Make();

                // Key: must use OnAppearingAsync (not RunSafely directly) to establish
                // _lifecycleCts. Without it, LifecycleToken = CancellationToken.None and
                // OnDisappearingAsync has nothing to cancel.
                var operationStarted    = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var cancellationObserved = false;

                vm.InitializeOperation = async ct =>
                {
                    operationStarted.SetResult();
                    try
                    {
                        await Task.Delay(30_000, ct);
                    }
                    catch (OperationCanceledException)
                    {
                        cancellationObserved = ct.IsCancellationRequested;
                        throw;
                    }
                };

                var runTask = vm.OnAppearingAsync();    // starts InitializeAsync which blocks
                await operationStarted.Task;            // wait until inside the operation
                await vm.OnDisappearingAsync();         // cancels _lifecycleCts
                await runTask;                          // drains cleanly

                IsTrue(cancellationObserved, "Token should be cancelled inside the operation");
                IsTrue(!vm.HasError,         "Cancellation is not an error");
                IsTrue(!vm.IsBusy,           "IsBusy should be false after cancellation");
            });

        await Run("OnDisappearingAsync → subsequent appearance gets a fresh token",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                await vm.OnDisappearingAsync();
                await vm.OnAppearingAsync();
                Eq(1, vm.InitializeCallCount, "InitializeCallCount after second appear");
                Eq(1, vm.RefreshCallCount,    "RefreshCallCount should be 1");
            });

        // ── Busy State ────────────────────────────────────────────────────────

        await Run("ExecuteSafelyAsync → IsBusy = true during operation, false after",
            async () =>
            {
                var (vm, _, _) = Make();
                var busyDuring = false;
                await vm.RunSafely(async ct =>
                {
                    busyDuring = vm.IsBusy;
                    await Task.CompletedTask;
                });
                IsTrue(busyDuring,  "IsBusy should be true during operation");
                IsTrue(!vm.IsBusy,  "IsBusy should be false after operation");
            });

        await Run("ExecuteSafelyAsync → re-entrant call is skipped while busy",
            async () =>
            {
                var (vm, _, _) = Make();
                var callCount = 0;
                var gate      = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

                var first = vm.RunSafely(async ct => { callCount++; await gate.Task; });
                await vm.RunSafely(ct => { callCount++; return Task.CompletedTask; });
                gate.SetResult();
                await first;
                Eq(1, callCount, "Second call should be skipped when IsBusy = true");
            });

        await Run("ExecuteSafelyAsync → clears IsBusy even when exception thrown",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.RunSafely(_ => throw new Exception("boom"), showErrorToUser: false);
                IsTrue(!vm.IsBusy, "IsBusy must be false after exception");
            });

        // ── Error Handling ────────────────────────────────────────────────────

        await Run("ExecuteSafelyAsync → exception sets HasError + ErrorMessage",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.RunSafely(_ => throw new InvalidOperationException("oops"),
                    showErrorToUser: false);
                IsTrue(vm.HasError,               "HasError should be true");
                Eq("oops", vm.ErrorMessage,       "ErrorMessage should match exception message");
                IsTrue(!vm.IsBusy,                "IsBusy should be false");
            });

        await Run("ExecuteSafelyAsync → handled error does NOT set HasError",
            async () =>
            {
                var (vm, _, err) = Make();
                err.Handled = true;
                await vm.RunSafely(_ => throw new InvalidOperationException("handled"),
                    showErrorToUser: false);
                IsTrue(!vm.HasError,  "HasError should be false when handler returns true");
                Eq(1, err.Calls.Count, "ErrorHandler should be called once");
            });

        await Run("ExecuteSafelyAsync → exception is forwarded to ErrorHandler",
            async () =>
            {
                var (vm, _, err) = Make();
                var ex = new InvalidOperationException("pipeline");
                await vm.RunSafely(_ => throw ex, showErrorToUser: false);
                Eq(1, err.Calls.Count, "ErrorHandler.Calls should have one entry");
                IsTrue(err.Calls[0].Exception == ex,
                    "ErrorHandler should receive original exception");
            });

        await Run("ExecuteSafelyAsync → showErrorToUser=true triggers ShowAlertAsync",
            async () =>
            {
                var (vm, msg, _) = Make();
                await vm.RunSafely(_ => throw new Exception("show me"), showErrorToUser: true);
                Eq(1, msg.Alerts.Count, "Should show exactly one alert");
            });

        await Run("ExecuteSafelyAsync → showErrorToUser=false suppresses ShowAlertAsync",
            async () =>
            {
                var (vm, msg, _) = Make();
                await vm.RunSafely(_ => throw new Exception("silent"), showErrorToUser: false);
                Eq(0, msg.Alerts.Count, "Should show no alerts");
            });

        await Run("ExecuteSafelyAsync → global ShowErrorsToUser=false suppresses alert",
            async () =>
            {
                var (vm, msg, _) = Make(new MauiFrameCoreOptions { ShowErrorsToUser = false });
                await vm.RunSafely(_ => throw new Exception("quiet"));
                Eq(0, msg.Alerts.Count, "Global option should suppress alert");
            });

        await Run("ExecuteSafelyAsync → per-call override wins over global option",
            async () =>
            {
                var (vm, msg, _) = Make(new MauiFrameCoreOptions { ShowErrorsToUser = false });
                await vm.RunSafely(_ => throw new Exception("override"), showErrorToUser: true);
                Eq(1, msg.Alerts.Count, "Per-call override should show alert despite global=false");
            });

        await Run("ExecuteSafelyAsync → clears previous error on next run",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.RunSafely(_ => throw new Exception("first"), showErrorToUser: false);
                IsTrue(vm.HasError, "Should have error after first run");
                await vm.RunSafely(_ => Task.CompletedTask);
                IsTrue(!vm.HasError,            "HasError cleared on successful run");
                IsTrue(vm.ErrorMessage is null, "ErrorMessage cleared on successful run");
            });

        // ── Cancellation ──────────────────────────────────────────────────────

        await Run("OperationCanceledException → does NOT set HasError",
            async () =>
            {
                var (vm, _, _) = Make();
                using var cts = new CancellationTokenSource();
                cts.Cancel();
                await vm.RunSafely(async ct => await Task.Delay(10_000, ct),
                    cancellationToken: cts.Token);
                IsTrue(!vm.HasError, "Cancellation should not set HasError");
                IsTrue(!vm.IsBusy,   "IsBusy should be false after cancellation");
            });

        await Run("External CancellationToken → cancels the linked operation token",
            async () =>
            {
                var (vm, _, _) = Make();
                using var cts = new CancellationTokenSource();
                var started  = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var observed = false;

                var task = vm.RunSafely(async ct =>
                {
                    started.SetResult();
                    try   { await Task.Delay(30_000, ct); }
                    catch (OperationCanceledException) { observed = ct.IsCancellationRequested; throw; }
                }, cancellationToken: cts.Token);

                await started.Task;
                cts.Cancel();
                await task;

                IsTrue(observed,     "External cancel should cancel linked token");
                IsTrue(!vm.HasError, "Cancellation is not an error");
            });

        // ── Retry ─────────────────────────────────────────────────────────────

        await Run("RetryAsync → resets initialized flag and re-runs InitializeAsync",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                Eq(1, vm.InitializeCallCount, "Should initialize once on first appear");
                await vm.RetryAsync();
                Eq(2, vm.InitializeCallCount, "RetryAsync should re-run InitializeAsync");
            });

        await Run("RetryAsync → works correctly after OnDisappearingAsync",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                await vm.OnDisappearingAsync();
                await vm.RetryAsync();
                Eq(2, vm.InitializeCallCount, "Retry after disappear should re-initialize");
                IsTrue(!vm.HasError, "Should not have error after successful retry");
            });

        await Run("RetryAsync → does not throw OperationCanceledException",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                Exception? caught = null;
                try   { await vm.RetryAsync(); }
                catch (Exception ex) { caught = ex; }
                IsTrue(caught is null,
                    $"RetryAsync should not throw, but got: {caught?.GetType().Name}: {caught?.Message}");
                IsTrue(!vm.HasError, "HasError should be false after clean retry");
            });

        // ── Return Value Overload ─────────────────────────────────────────────

        await Run("ExecuteSafelyAsync<T> → returns value on success",
            async () =>
            {
                var (vm, _, _) = Make();
                var result = await vm.RunSafely(_ => Task.FromResult(42));
                Eq(42, result, "Should return the value from the operation");
            });

        await Run("ExecuteSafelyAsync<T> → returns default(T) on exception",
            async () =>
            {
                var (vm, _, _) = Make();
                var result = await vm.RunSafely<int>(_ => throw new Exception("fail"));
                Eq(0, result, "Should return default(int) on failure");
            });

        await Run("ExecuteSafelyAsync<T> → returns default(T) on cancellation",
            async () =>
            {
                var (vm, _, _) = Make();
                using var cts = new CancellationTokenSource();
                cts.Cancel();
                var result = await vm.RunSafely<string>(
                    async ct => { await Task.Delay(10_000, ct); return "never"; },
                    cancellationToken: cts.Token);
                IsTrue(result is null, "Should return null on cancellation");
            });

        // ── Observable Properties ─────────────────────────────────────────────

        await Run("IsBusy=true → IsNotBusy=false",
            async () =>
            {
                var (vm, _, _) = Make();
                var notBusyDuring = true;
                await vm.RunSafely(async ct =>
                {
                    notBusyDuring = vm.IsNotBusy;
                    await Task.CompletedTask;
                });
                IsTrue(!notBusyDuring, "IsNotBusy should be false while busy");
                IsTrue(vm.IsNotBusy,   "IsNotBusy should be true when idle and no error");
            });

        await Run("HasError=true → IsNotBusy=false",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.RunSafely(_ => throw new Exception("e"), showErrorToUser: false);
                IsTrue(!vm.IsNotBusy, "IsNotBusy should be false when HasError is true");
            });

        await Run("Title → raises PropertyChanged",
            async () =>
            {
                var (vm, _, _) = Make();
                var raised = new List<string?>();
                vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
                vm.Title = "Hello MauiFrame";
                await Task.CompletedTask;
                IsTrue(raised.Contains("Title"), "Should raise PropertyChanged for Title");
            });

        await Run("IsBusy change → raises PropertyChanged for IsBusy AND IsNotBusy",
            async () =>
            {
                var (vm, _, _) = Make();
                var raised = new List<string?>();
                vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
                await vm.RunSafely(_ => Task.CompletedTask);
                IsTrue(raised.Contains("IsBusy"),    "Should raise IsBusy");
                IsTrue(raised.Contains("IsNotBusy"), "Should raise IsNotBusy when IsBusy changes");
            });

        await Run("HasError change → raises PropertyChanged for HasError AND IsNotBusy",
            async () =>
            {
                var (vm, _, _) = Make();
                var raised = new List<string?>();
                vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
                await vm.RunSafely(_ => throw new Exception("x"), showErrorToUser: false);
                IsTrue(raised.Contains("HasError"),  "Should raise HasError");
                IsTrue(raised.Contains("IsNotBusy"), "Should raise IsNotBusy when HasError changes");
            });

        // ── RetryCommand (ICommand) ───────────────────────────────────────────

        await Run("RetryCommand.CanExecute → true when idle",
            async () =>
            {
                var (vm, _, _) = Make();
                IsTrue(vm.RetryCommand.CanExecute(null), "CanExecute should be true when idle");
                await Task.CompletedTask;
            });

        await Run("RetryCommand.Execute → invokes RetryAsync via ICommand",
            async () =>
            {
                var (vm, _, _) = Make();
                await vm.OnAppearingAsync();
                Eq(1, vm.InitializeCallCount, "First init");
                vm.RetryCommand.Execute(null);
                await Task.Delay(200); // let async void Execute complete
                Eq(2, vm.InitializeCallCount, "RetryCommand should re-run InitializeAsync");
            });

        // ── Failure Recovery ──────────────────────────────────────────────────

        await Run("InitializeAsync throws → HasError set, _isInitialized stays false",
            async () =>
            {
                var (vm, _, _) = Make();
                vm.InitializeOperation = _ => throw new Exception("init failed");
                await vm.OnAppearingAsync();
                IsTrue(vm.HasError, "HasError should be set after InitializeAsync throws");
                // Because HasError=true after failure, _isInitialized is NOT set.
                // Next OnAppearingAsync should attempt init again.
                vm.InitializeOperation = null; // fix the operation
                await vm.OnAppearingAsync();
                Eq(2, vm.InitializeCallCount, "Should retry init on next appear after failure");
                IsTrue(!vm.HasError, "Should have no error after successful second init");
            });

        await Run("InitializeAsync throws → retry on next appear clears HasError",
            async () =>
            {
                var (vm, _, _) = Make();
                vm.InitializeOperation = _ => throw new Exception("transient");
                await vm.OnAppearingAsync();
                IsTrue(vm.HasError, "Should have error");
                vm.InitializeOperation = null;
                await vm.OnAppearingAsync();
                IsTrue(!vm.HasError,            "HasError should clear on successful retry");
                IsTrue(vm.ErrorMessage is null, "ErrorMessage should be null after recovery");
            });

        // ── Options ───────────────────────────────────────────────────────────

        await Run("LogCancellations=false → silently swallows cancellation",
            async () =>
            {
                var (vm, _, _) = Make(new MauiFrameCoreOptions { LogCancellations = false });
                using var cts = new CancellationTokenSource();
                cts.Cancel();
                await vm.RunSafely(async ct => await Task.Delay(10_000, ct),
                    cancellationToken: cts.Token);
                IsTrue(!vm.HasError, "Should not have error");
            });

        await Run("DefaultErrorTitle → used in ShowAlertAsync title",
            async () =>
            {
                var (vm, msg, _) = Make(new MauiFrameCoreOptions { DefaultErrorTitle = "Oops!" });
                await vm.RunSafely(_ => throw new Exception("err"), showErrorToUser: true);
                Eq(1,       msg.Alerts.Count,          "Should show one alert");
                Eq("Oops!", msg.Alerts[0].Title,        "Alert title should use DefaultErrorTitle");
            });

        // ── Summary ───────────────────────────────────────────────────────────

        Console.WriteLine();
        Console.WriteLine("===========================================");
        Console.ForegroundColor = _failed == 0 ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"  Results: {_passed} passed, {_failed} failed");
        Console.ResetColor();

        if (_failures.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  Failed tests:");
            foreach (var f in _failures)
                Console.WriteLine($"    ✗ {f}");
            Console.ResetColor();
        }

        Console.WriteLine("===========================================");
        Environment.Exit(_failed > 0 ? 1 : 0);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static (TestViewModel vm, FakeMessageService msg, FakeErrorHandler err) Make(
        MauiFrameCoreOptions? options = null)
    {
        var msg = new FakeMessageService();
        var err = new FakeErrorHandler();
        var vm  = new TestViewModel(
            NullLogger.Instance, msg, err,
            options ?? new MauiFrameCoreOptions());
        return (vm, msg, err);
    }

    private static async Task Run(string name, Func<Task> test)
    {
        Console.Write($"  {name} ...");
        try
        {
            await test();
            _passed++;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" ✓");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            _failed++;
            _failures.Add(name);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($" ✗\n      → {ex.Message}");
            Console.ResetColor();
        }
    }

    private static void IsTrue(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Eq<T>(T expected, T actual, string label)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"{label}: expected [{expected}], got [{actual}]");
    }
}
