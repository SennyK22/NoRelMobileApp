using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using NoRel.ViewModels;
using NoRel.Services;
using NoRel.Views;

namespace NoRel
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<NotesRepository>();

            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<EditorViewModel>();
            builder.Services.AddTransient<FavoritesViewModel>();

            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<EditorPage>();
            builder.Services.AddTransient<FavoritesPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
