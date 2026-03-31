# MauiFrame

A production-grade, reusable MVVM framework for .NET MAUI — designed as a clean plugin you install and forget.

[![NuGet](https://img.shields.io/nuget/v/MauiFrame.Core.svg)](https://www.nuget.org/packages/MauiFrame.Core)
[![NuGet](https://img.shields.io/nuget/v/MauiFrame.svg)](https://www.nuget.org/packages/MauiFrame)
[![CI](https://github.com/Isaac-Zimba-J/MauiFrame/actions/workflows/ci.yml/badge.svg)](https://github.com/Isaac-Zimba-J/MauiFrame/actions)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## Packages

| Package | Description |
|---|---|
| `MauiFrame.Core` | Abstractions + BaseViewModel. No MAUI UI dependency — fully unit testable. |
| `MauiFrame` | MAUI implementations: ShellNavigationService, AlertMessageService, BasePage, UseMauiFrame() entry point. |

## Quick Start

### 1. Install

```bash
dotnet add package MauiFrame
```

### 2. Register in MauiProgram.cs

```csharp
builder
    .UseMauiApp<App>()
    .UseMauiFrame(options =>
    {
        options.ShowErrorsToUser = true;
        options.DefaultErrorTitle = "Oops!";
        options.InitializeOnce = true;
    });

// Register your ViewModels
builder.Services.AddTransient<HomeViewModel>();
builder.Services.AddTransient<HomePage>();
```

### 3. Create a ViewModel

```csharp
public partial class HomeViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    [ObservableProperty]
    private ObservableCollection<Product> _products = [];

    public HomeViewModel(
        INavigationService navigation,
        ILogger<HomeViewModel> logger,
        IMessageService messageService,
        IErrorHandler errorHandler,
        MauiFrameCoreOptions options)
        : base(logger, messageService, errorHandler, options) =>
        _navigation = navigation;

    // Called once on first appearance
    protected override Task InitializeAsync(CancellationToken cancellationToken) =>
        ExecuteSafelyAsync(async ct =>
        {
            var data = await _myService.GetProductsAsync(ct);
            Products = new ObservableCollection<Product>(data);
        });

    // Called on every re-appearance
    protected override Task RefreshAsync(CancellationToken cancellationToken) =>
        ExecuteSafelyAsync(async ct => { /* refresh stale data */ });

    [RelayCommand]
    private Task SelectProduct(Product p) =>
        ExecuteSafelyAsync(ct =>
            _navigation.NavigateToAsync("detail", new() { ["product"] = p }));
}
```

### 4. Create a Page

```csharp
public class HomePage : BasePage<HomeViewModel>
{
    public HomePage(HomeViewModel vm) : base(vm)
    {
        InitializeComponent(); // lifecycle wired automatically
    }
}
```

That's it. `OnAppearing` → `InitializeAsync`. `OnDisappearing` → cancels in-flight operations.

---

## Built-in State

Your XAML binds directly to BaseViewModel properties:

```xml
<ActivityIndicator IsRunning="{Binding IsBusy}" IsVisible="{Binding IsBusy}" />
<Label Text="{Binding ErrorMessage}" IsVisible="{Binding HasError}" TextColor="Red" />
<Button Text="Retry" IsVisible="{Binding HasError}" Command="{Binding RetryCommand}" />
```

---

## Swapping Services

Every service is replaceable via DI — no subclassing required:

```csharp
// Replace the error handler with Sentry
builder.UseMauiFrame(options =>
{
    options.ErrorHandlerType = typeof(SentryErrorHandler);
});

// Or register your own after the fact (takes precedence)
builder.Services.AddSingleton<INavigationService, MyCustomNavigationService>();
```

---

## Testing

`MauiFrame.Core` has zero MAUI UI dependencies. Test ViewModels with plain xUnit:

```csharp
public class HomeViewModelTests
{
    private HomeViewModel CreateSut() => new(
        new FakeNavigationService(),
        NullLogger<HomeViewModel>.Instance,
        new FakeMessageService(),
        new FakeErrorHandler(),
        new MauiFrameCoreOptions());

    [Fact]
    public async Task OnAppearing_LoadsProducts()
    {
        var vm = CreateSut();
        await vm.OnAppearingAsync();
        Assert.NotEmpty(vm.Products);
        Assert.False(vm.HasError);
    }
}
```

---

## Architecture

```
MauiFrame.Core          → Abstractions + BaseViewModel (net10.0 — no MAUI UI)
MauiFrame               → Implementations + UseMauiFrame() (net10.0-android/ios/maccatalyst/windows)
MauiFrame.Extensions.*  → Future opt-in extensions (Http, Analytics, Storage)
```

---

## Roadmap

- [ ] `MauiFrame.Extensions.Http` — typed HttpClient with retry + auth token injection
- [ ] `MauiFrame.Extensions.Analytics` — IAnalyticsService abstraction
- [ ] `MauiFrame.Extensions.Storage` — ILocalStorageService abstraction
- [ ] Source generator for ViewModel registration

## License

MIT — see [LICENSE](LICENSE)
