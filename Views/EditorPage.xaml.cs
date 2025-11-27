using NoRel.ViewModels;

namespace NoRel.Views;

public partial class EditorPage : ContentPage
{
	public EditorPage(EditorViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}