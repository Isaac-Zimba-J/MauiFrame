using MauiFrame.Lifecycle;
using MauiFrame.Sample.ViewModels;

namespace MauiFrame.Sample.Pages;

/// <summary>
/// HomePage — lifecycle wired automatically by BasePage.
/// No OnAppearing/OnDisappearing boilerplate needed here.
/// ViewModel is strongly typed — access it directly in code-behind if needed.
/// </summary>
public class HomePage : BasePage<HomeViewModel>
{
    public HomePage(HomeViewModel vm) : base(vm)
    {
        // In a real app this would be InitializeComponent() from XAML
        // Inline layout shown here for the sample
        Content = new VerticalStackLayout
        {
            Padding = 24,
            Spacing = 16,
            Children =
            {
                new Label()
                    .Bind(Label.TextProperty, nameof(vm.WelcomeMessage))
                    .FontSize(24),

                new ActivityIndicator()
                    .Bind(ActivityIndicator.IsRunningProperty, nameof(vm.IsBusy))
                    .Bind(ActivityIndicator.IsVisibleProperty, nameof(vm.IsBusy)),

                new Label { TextColor = Colors.Red }
                    .Bind(Label.TextProperty, nameof(vm.ErrorMessage))
                    .Bind(Label.IsVisibleProperty, nameof(vm.HasError)),

                new Button { Text = "Simulate Error" }
                    .BindCommand(nameof(vm.SimulateErrorCommand)),

                new Button { Text = "Retry" }
                    .Bind(Button.IsVisibleProperty, nameof(vm.HasError))
                    .BindCommand(nameof(vm.RetryCommand)),

                new Button { Text = "Show Confirm" }
                    .BindCommand(nameof(vm.ShowConfirmCommand)),
            }
        };
    }
}
