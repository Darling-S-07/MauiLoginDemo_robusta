using Microsoft.Maui.Networking;

namespace MauiLoginDemo.Services
{
    /// <summary>
    /// Envuelve Connectivity.Current para poder:
    ///  1) Consultarlo sincrónicamente antes de cada request (IsConnected).
    ///  2) Suscribirse a cambios en tiempo real (ConnectivityChanged) y
    ///     notificar a la UI mediante un evento propio (OnChanged),
    ///     para que cualquier página pueda mostrar/ocultar su banner
    ///     "Sin conexión" sin duplicar la suscripción nativa.
    /// </summary>
    public class ConnectivityService : IDisposable
    {
        private readonly IConnectivity _connectivity;

        /// <summary>Se dispara cada vez que cambia el estado de red. true = hay internet.</summary>
        public event EventHandler<bool>? OnChanged;

        public ConnectivityService(IConnectivity? connectivity = null)
        {
            _connectivity = connectivity ?? Connectivity.Current;
            _connectivity.ConnectivityChanged += HandleConnectivityChanged;
        }

        /// <summary>True si hay acceso a internet en este momento (requisito 1).</summary>
        public bool IsConnected => _connectivity.NetworkAccess == NetworkAccess.Internet;

        public NetworkAccess CurrentAccess => _connectivity.NetworkAccess;

        private void HandleConnectivityChanged(object? sender, ConnectivityChangedEventArgs e)
        {
            var connected = e.NetworkAccess == NetworkAccess.Internet;
            // MainThread porque la UI (banner) solo puede actualizarse desde el hilo principal.
            MainThread.BeginInvokeOnMainThread(() => OnChanged?.Invoke(this, connected));
        }

        public void Dispose()
        {
            _connectivity.ConnectivityChanged -= HandleConnectivityChanged;
        }
    }
}
