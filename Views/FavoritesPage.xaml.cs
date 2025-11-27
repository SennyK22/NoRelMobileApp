using NoRel.ViewModels;

namespace NoRel.Views;

public partial class FavoritesPage : ContentPage
{
	 public FavoritesPage(FavoritesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as FavoritesViewModel)?.Reload();
    }
}