using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using MauiLoginDemo.Services;
using MauiLoginDemo.Views;
using Plugin.LocalNotification;

namespace MauiLoginDemo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()               // Habilita Toast / Snackbar
                .UseLocalNotification()                  // Habilita notificaciones locales
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Servicios
            builder.Services.AddSingleton<ConnectivityService>();
            builder.Services.AddSingleton<AuthService>();

            // Páginas (Transient: una instancia nueva cada vez que se navega)
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ProfilePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
