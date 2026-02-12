using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using commtoolkit.Services;
using commtoolkit.ViewModels;
using commtoolkit.Views;

namespace commtoolkit
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Enregistrement des services
            builder.Services.AddSingleton<DatabaseService>();

            // Enregistrement des ViewModels
            builder.Services.AddTransient<CategoryViewModel>();

            // Enregistrement des Pages
            builder.Services.AddTransient<CategoryPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
