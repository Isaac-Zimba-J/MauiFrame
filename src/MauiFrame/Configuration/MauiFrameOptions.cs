using MauiFrame.Core.Configuration;
using MauiFrame.ErrorHandling;
using MauiFrame.Messaging;
using MauiFrame.Navigation;

namespace MauiFrame.Configuration;

/// <summary>
/// Full configuration surface for AddMauiFrame().
/// All Type properties default to the built-in implementations.
/// Override any of them to swap a service globally — no other code changes needed.
/// </summary>
public sealed class MauiFrameOptions : MauiFrameCoreOptions
{
    /// <summary>Default: ShellNavigationService</summary>
    public Type NavigationServiceType { get; set; } = typeof(ShellNavigationService);

    /// <summary>Default: AlertMessageService</summary>
    public Type MessageServiceType    { get; set; } = typeof(AlertMessageService);

    /// <summary>Default: DefaultErrorHandler</summary>
    public Type ErrorHandlerType      { get; set; } = typeof(DefaultErrorHandler);

    /// <summary>Default: NoOpToastService (replace with MauiToastService in MAUI apps)</summary>
    public Type ToastServiceType      { get; set; } = typeof(NoOpToastService);
}
