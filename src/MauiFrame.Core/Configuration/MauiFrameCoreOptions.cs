namespace MauiFrame.Core.Configuration;

/// <summary>
/// Shared options that flow from UseMauiFrame() into Core services.
/// Registered as a singleton so any service can inject and read it.
/// </summary>
public class MauiFrameCoreOptions
{
    /// <summary>
    /// When true, BaseViewModel shows an alert to the user on unhandled errors.
    /// Set false if your IErrorHandler fully manages user-facing error UX.
    /// Default: true
    /// </summary>
    public bool ShowErrorsToUser { get; set; } = true;

    /// <summary>
    /// Default alert title used when showing errors.
    /// Default: "Error"
    /// </summary>
    public string DefaultErrorTitle { get; set; } = "Error";

    /// <summary>
    /// When true, OperationCanceledException is logged at Debug level (silent).
    /// When false, it is swallowed entirely with no log output.
    /// Default: true
    /// </summary>
    public bool LogCancellations { get; set; } = true;

    /// <summary>
    /// When true, InitializeAsync is only called once per ViewModel instance.
    /// When false, it is called on every OnAppearingAsync.
    /// Default: true
    /// </summary>
    public bool InitializeOnce { get; set; } = true;
}
