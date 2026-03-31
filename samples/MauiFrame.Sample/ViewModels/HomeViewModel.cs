using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiFrame.Core.Abstractions;
using MauiFrame.Core.Configuration;
using MauiFrame.Core.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiFrame.Sample.ViewModels;

/// <summary>
/// Sample ViewModel demonstrating MauiFrame patterns.
/// Notice: zero infrastructure boilerplate — only business logic.
/// </summary>
public partial class HomeViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private ObservableCollection<string> _items = [];

    [ObservableProperty]
    private string _welcomeMessage = string.Empty;

    public HomeViewModel(
        INavigationService navigation,
        ILogger<HomeViewModel> logger,
        IMessageService messageService,
        IErrorHandler errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options)
    {
        _navigation = navigation;
        Title = "Home";
    }

    // Called once on first appearance — load initial data
    protected override async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(500, cancellationToken); // simulate async data load
        WelcomeMessage = "Welcome to MauiFrame!";
        Items = ["Item One", "Item Two", "Item Three"];
    }

    // Called on re-appearance — refresh stale data
    protected override async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(200, cancellationToken);
        // Refresh logic here
    }

    [RelayCommand]
    private Task GoToDetail(string item) =>
        ExecuteSafelyAsync(ct =>
            _navigation.NavigateToAsync(
                "detail",
                new Dictionary<string, object> { ["item"] = item }));

    [RelayCommand]
    private Task SimulateError() =>
        ExecuteSafelyAsync(_ => throw new InvalidOperationException(
            "This is a simulated error — notice how HasError and ErrorMessage are set automatically."));

    [RelayCommand]
    private Task ShowConfirm() =>
        ExecuteSafelyAsync(async ct =>
        {
            var confirmed = await MessageService.ShowConfirmAsync(
                "Confirm Action",
                "Do you want to proceed?");

            if (confirmed)
                await MessageService.ShowToastAsync("Action confirmed!");
        });
}
