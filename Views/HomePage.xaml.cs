using NoRel.ViewModels;

namespace NoRel.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as ViewModels.HomeViewModel)?.Reload();
    }
}
