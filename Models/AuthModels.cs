namespace MauiLoginDemo.Models
{
    // Cuerpo que se envía al endpoint de login
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // Respuesta de https://dummyjson.com/auth/login
    public class LoginResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;

        // En versiones nuevas de dummyjson el token viene como "accessToken"
        public string AccessToken { get; set; } = string.Empty;

        // Se mantiene por compatibilidad con versiones anteriores de la API ("token")
        public string Token { get; set; } = string.Empty;
    }

    // Respuesta de https://dummyjson.com/auth/me
    public class UserProfile
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
