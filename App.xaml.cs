using MauiLoginDemo.Services;
using MauiLoginDemo.Views;

namespace MauiLoginDemo
{
    public partial class App : Application
    {
        private readonly AuthService _authService;

        public App(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            // Página temporal mientras se revisa si hay una sesión guardada
            MainPage = new ContentPage
            {
                Content = new ActivityIndicator
                {
                    IsRunning = true,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                }
            };
        }

        protected override async void OnStart()
        {
            base.OnStart();
            await CheckAutoLoginAsync();
        }

        private async Task CheckAutoLoginAsync()
        {
            var isLoggedIn = await _authService.IsLoggedInAsync();

            var services = IPlatformApplication.Current!.Services;

            MainPage = isLoggedIn
                ? new NavigationPage(services.GetService<ProfilePage>())
                : new NavigationPage(services.GetService<LoginPage>());
        }
    }
}
