// Authentication service interface
namespace NeuraGraph.Authentication
{
    public interface IAuthenticationService
    {
        Task<AuthResult> Register(string email, string password);
        Task<AuthResult> Login(string email, string password);
        Task<bool> ValidateToken(string token);
        Task Logout(string userId);
        Task<RefreshTokenResult> RefreshToken(string refreshToken);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public User User { get; set; }
    }

    public class RefreshTokenResult
    {
        public bool Success { get; set; }
        public string AccessToken { get; set; }
    }

    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
