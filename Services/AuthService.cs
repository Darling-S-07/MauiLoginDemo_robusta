using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MauiLoginDemo.Models;

namespace MauiLoginDemo.Services
{
    // Resultado del intento de login, para poder mostrar mensajes claros en la UI
    public class LoginResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsConnectivityError { get; set; }

        public static LoginResult Ok() => new() { Success = true };
        public static LoginResult Fail(string message, bool isConnectivityError = false) =>
            new() { Success = false, ErrorMessage = message, IsConnectivityError = isConnectivityError };
    }

    public class AuthService
    {
        private const string TokenKey = "auth_token";
        private const string UserNameKey = "user_name";

        private readonly HttpClient _httpClient;
        private readonly ConnectivityService _connectivityService;

        // dummyjson.com no requiere configuración extra de base address,
        // pero lo dejamos centralizado por si luego cambia el backend.
        private const string BaseUrl = "https://dummyjson.com";

        public const string NoInternetMessage = "No hay conexión a internet. Verifica tu red e inténtalo de nuevo.";
        public const string TimeoutMessage = "La conexión tardó demasiado (tiempo de espera agotado). Inténtalo de nuevo.";
        public const string ServerUnreachableMessage = "No se pudo conectar con el servidor. Verifica tu conexión a internet.";

        public AuthService(ConnectivityService connectivityService)
        {
            _connectivityService = connectivityService;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        /// <summary>
        /// Autentica contra /auth/login. Si tiene éxito, guarda el token en SecureStorage
        /// y el nombre de usuario en Preferences. Nunca guarda la contraseña.
        /// Requisito 1: se verifica Connectivity.Current.NetworkAccess ANTES de llamar a la red.
        /// Requisito 3: HttpRequestException, TaskCanceledException (timeout) y códigos != 200
        ///              se traducen a mensajes claros para la UI.
        /// </summary>
        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            // 1) Verificación de conectividad antes de la solicitud.
            if (!_connectivityService.IsConnected)
            {
                return LoginResult.Fail(NoInternetMessage, isConnectivityError: true);
            }

            try
            {
                var request = new LoginRequest
                {
                    Username = username,
                    Password = password
                };

                using var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/auth/login", request);

                if (response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    // dummyjson responde 400 (o 401 según versión) cuando el usuario o contraseña son incorrectos
                    return LoginResult.Fail("Usuario o contraseña incorrectos.");
                }

                // 3) Código de estado distinto de 200/2xx -> mensaje claro con el código.
                if (!response.IsSuccessStatusCode)
                {
                    return LoginResult.Fail($"Error del servidor (código {(int)response.StatusCode}). Inténtalo de nuevo.");
                }

                var content = await response.Content.ReadFromJsonAsync<LoginResponse>();

                // Según la versión de la API, el campo puede llamarse accessToken o token
                var token = !string.IsNullOrWhiteSpace(content?.AccessToken)
                    ? content!.AccessToken
                    : content?.Token;

                if (string.IsNullOrWhiteSpace(token))
                {
                    return LoginResult.Fail("La respuesta del servidor no incluyó un token válido.");
                }

                await SecureStorage.Default.SetAsync(TokenKey, token);
                Preferences.Default.Set(UserNameKey, content?.Username ?? username);

                return LoginResult.Ok();
            }
            catch (TaskCanceledException)
            {
                // Se dispara por el Timeout del HttpClient (15s) cuando no hay respuesta a tiempo.
                return LoginResult.Fail(TimeoutMessage, isConnectivityError: true);
            }
            catch (HttpRequestException)
            {
                // DNS, servidor caído, conexión rechazada, etc.
                return LoginResult.Fail(ServerUnreachableMessage, isConnectivityError: true);
            }
            catch (JsonException)
            {
                return LoginResult.Fail("La respuesta del servidor no se pudo interpretar.");
            }
            catch (Exception ex)
            {
                return LoginResult.Fail($"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el perfil del usuario autenticado llamando a /auth/me con el token guardado.
        /// </summary>
        public async Task<(UserProfile? Profile, string? Error, bool IsConnectivityError)> GetProfileAsync()
        {
            if (!_connectivityService.IsConnected)
            {
                return (null, NoInternetMessage, true);
            }

            try
            {
                var token = await SecureStorage.Default.GetAsync(TokenKey);

                if (string.IsNullOrWhiteSpace(token))
                {
                    return (null, "No hay una sesión activa.", false);
                }

                using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/auth/me");
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                using var response = await _httpClient.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    // Token inválido o expirado: limpiamos la sesión guardada
                    Logout();
                    return (null, "Tu sesión expiró. Inicia sesión de nuevo.", false);
                }

                if (!response.IsSuccessStatusCode)
                {
                    return (null, $"No se pudo obtener el perfil (código {(int)response.StatusCode}).", false);
                }

                var profile = await response.Content.ReadFromJsonAsync<UserProfile>();
                return (profile, null, false);
            }
            catch (TaskCanceledException)
            {
                return (null, TimeoutMessage, true);
            }
            catch (HttpRequestException)
            {
                return (null, ServerUnreachableMessage, true);
            }
            catch (Exception ex)
            {
                return (null, $"Ocurrió un error inesperado: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Indica si existe un token guardado (para el inicio de sesión automático).
        /// </summary>
        public async Task<bool> IsLoggedInAsync()
        {
            var token = await SecureStorage.Default.GetAsync(TokenKey);
            return !string.IsNullOrWhiteSpace(token);
        }

        public string? GetSavedUserName() => Preferences.Default.Get<string?>(UserNameKey, null);

        /// <summary>
        /// Elimina el token y los datos de sesión guardados.
        /// </summary>
        public void Logout()
        {
            SecureStorage.Default.Remove(TokenKey);
            Preferences.Default.Remove(UserNameKey);
        }
    }
}
