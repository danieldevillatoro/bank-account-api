using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Interface.Security
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest req, string? ua, string? ip);
        Task<AuthResponse> LoginAsync(LoginRequest req, string? ua, string? ip);
        Task<AuthResponse> RefreshAsync(Guid userId, string refreshToken, string? ua, string? ip);
        Task LogoutAsync(Guid userId, string refreshToken);
    }
}
