using NoRel.Views;

namespace NoRel
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(EditorPage), typeof(EditorPage));
            Routing.RegisterRoute(nameof(FavoritesPage), typeof(FavoritesPage));
        }
    }
}
