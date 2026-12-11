using MauiLoginDemo.Services;

namespace MauiLoginDemo.Views
{
    public partial class ProfilePage : ContentPage
    {
        private readonly AuthService _authService;
        private readonly ConnectivityService _connectivityService;

        public ProfilePage(AuthService authService, ConnectivityService connectivityService)
        {
            InitializeComponent();
            _authService = authService;
            _connectivityService = connectivityService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            OfflineBanner.IsVisible = !_connectivityService.IsConnected;
            _connectivityService.OnChanged += OnConnectivityChanged;
            await LoadProfileAsync();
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

        private async void OnRetryClicked(object sender, EventArgs e) => await LoadProfileAsync();

        private async Task LoadProfileAsync()
        {
            ErrorLayout.IsVisible = false;
            ContentLayout.IsVisible = false;

            // Requisito 1: verificación explícita antes de la solicitud.
            if (!_connectivityService.IsConnected)
            {
                ShowError(AuthService.NoInternetMessage);
                return;
            }

            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            var (profile, error, isConnectivityError) = await _authService.GetProfileAsync();

            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;

            if (profile is null)
            {
                if (isConnectivityError)
                {
                    // Error de red/timeout: dejamos el botón Reintentar, no cerramos sesión.
                    ShowError(error ?? "No se pudo cargar el perfil.");
                    return;
                }

                // Token inválido/expirado u otro error de negocio: el servicio ya limpió
                // la sesión, así que regresamos al login mostrando el motivo.
                await NotificationService.ShowToastAsync(error ?? "No se pudo cargar el perfil.");
                GoToLogin();
                return;
            }

            NameLabel.Text = string.IsNullOrWhiteSpace(profile.FullName) ? profile.Username : profile.FullName;
            EmailLabel.Text = profile.Email;

            if (!string.IsNullOrWhiteSpace(profile.Image))
            {
                ProfileImage.Source = ImageSource.FromUri(new Uri(profile.Image));
            }

            ContentLayout.IsVisible = true;
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLayout.IsVisible = true;
        }

        private void OnLogoutClicked(object sender, EventArgs e)
        {
            _authService.Logout();
            GoToLogin();
        }

        private void GoToLogin()
        {
            Application.Current!.MainPage = new NavigationPage(
                IPlatformApplication.Current!.Services.GetService<LoginPage>());
        }
    }
}
