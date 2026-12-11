using CommunityToolkit.Maui.Alerts;
using MauiLoginDemo.Services;

namespace MauiLoginDemo.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly AuthService _authService;
        private readonly ConnectivityService _connectivityService;

        public LoginPage(AuthService authService, ConnectivityService connectivityService)
        {
            InitializeComponent();
            _authService = authService;
            _connectivityService = connectivityService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Estado inicial del banner al entrar a la página.
            OfflineBanner.IsVisible = !_connectivityService.IsConnected;

            // Requisito 2: nos suscribimos para reaccionar en tiempo real.
            _connectivityService.OnChanged += OnConnectivityChanged;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _connectivityService.OnChanged -= OnConnectivityChanged;
        }

        private void OnConnectivityChanged(object? sender, bool isConnected)
        {
            OfflineBanner.IsVisible = !isConnected;

            if (isConnected)
            {
                _ = NotificationService.ShowToastAsync("Conexión restablecida");
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e) => await AttemptLoginAsync();

        private async void OnRetryClicked(object sender, EventArgs e) => await AttemptLoginAsync();

        private async Task AttemptLoginAsync()
        {
            // Limpiar mensajes previos
            UsernameErrorLabel.IsVisible = false;
            PasswordErrorLabel.IsVisible = false;
            GeneralErrorLabel.IsVisible = false;
            RetryButton.IsVisible = false;

            var username = UsernameEntry.Text?.Trim() ?? string.Empty;
            var password = PasswordEntry.Text ?? string.Empty;

            // Validación de campos vacíos
            var hasError = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                UsernameErrorLabel.Text = "El usuario es obligatorio.";
                UsernameErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                PasswordErrorLabel.Text = "La contraseña es obligatoria.";
                PasswordErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (hasError)
                return;

            // Requisito 1: verificación explícita antes de disparar la solicitud,
            // además de la que ya hace AuthService internamente.
            if (!_connectivityService.IsConnected)
            {
                GeneralErrorLabel.Text = AuthService.NoInternetMessage;
                GeneralErrorLabel.IsVisible = true;
                RetryButton.IsVisible = true;
                return;
            }

            await SetLoadingAsync(true);

            var result = await _authService.LoginAsync(username, password);

            await SetLoadingAsync(false);

            if (!result.Success)
            {
                GeneralErrorLabel.Text = result.ErrorMessage;
                GeneralErrorLabel.IsVisible = true;
                // Botón Reintentar visible para cualquier error de comunicación (requisito 3).
                RetryButton.IsVisible = true;
                return;
            }

            // Requisito 4: notificación al completar la operación con éxito.
            await NotificationService.ShowSnackbarAsync($"Bienvenido, {username} 👋");
            await NotificationService.ShowLocalNotificationAsync("Sesión iniciada", $"Hola {username}, tu sesión se inició correctamente.");

            // Login correcto: navegar al perfil y limpiar el stack para que
            // "Atrás" no regrese al login.
            Application.Current!.MainPage = new NavigationPage(
                IPlatformApplication.Current!.Services.GetService<ProfilePage>());
        }

        private Task SetLoadingAsync(bool isLoading)
        {
            LoginButton.IsEnabled = !isLoading;
            LoadingIndicator.IsVisible = isLoading;
            LoadingIndicator.IsRunning = isLoading;
            return Task.CompletedTask;
        }
    }
}
