using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;

namespace MauiLoginDemo.Services
{
    /// <summary>
    /// Centraliza la forma de avisar al usuario cuando termina una operación
    /// (requisito 4). Usa:
    ///  - Snackbar/Toast del .NET MAUI Community Toolkit para feedback inmediato en pantalla.
    ///  - Plugin.LocalNotification para una notificación del sistema (aparece aunque
    ///    la app esté en segundo plano), útil para operaciones largas (ej. login).
    /// </summary>
    public static class NotificationService
    {
        public static async Task ShowToastAsync(string message, ToastDuration duration = ToastDuration.Short)
        {
            var toast = Toast.Make(message, duration, 14);
            await toast.Show();
        }

        public static async Task ShowSnackbarAsync(string message, string actionText = "OK", Action? action = null)
        {
            action ??= () => { };

            var options = new SnackbarOptions
            {
                BackgroundColor = Colors.Black,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.Orange,
                CornerRadius = new CornerRadius(8),
                Font = Microsoft.Maui.Font.SystemFontOfSize(14),
                ActionButtonFont = Microsoft.Maui.Font.SystemFontOfSize(14)
            };

            var snackbar = Snackbar.Make(
                message,
                action,
                actionText,
                TimeSpan.FromSeconds(4),
                options);

            await snackbar.Show();
        }

        /// <summary>
        /// Notificación local del sistema operativo. Se usa al completar operaciones
        /// relevantes (ej. "Sesión iniciada correctamente") aun si el usuario
        /// cambió de app.
        /// </summary>
        public static async Task ShowLocalNotificationAsync(string title, string message)
        {
            var request = new NotificationRequest
            {
                NotificationId = Environment.TickCount,
                Title = title,
                Description = message,
                ReturningData = "operation_completed",
                Schedule =
        {
            NotifyTime = DateTime.Now.AddSeconds(1)
        }
            };

            await LocalNotificationCenter.Current.Show(request);
        }
    }
}
