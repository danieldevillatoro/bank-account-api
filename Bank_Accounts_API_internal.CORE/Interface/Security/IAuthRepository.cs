

using Bank_Accounts_API_internal.CORE.Model.Request;

namespace Bank_Accounts_API_internal.CORE.Interface.Security
{
    public interface IAuthRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task<Guid> CreateUserAsync(string email, byte[] hash, byte[] salt, string fullName);
        Task<UserRow?> GetUserByEmailAsync(string email);
        Task SaveRefreshTokenAsync(Guid userId, string token, DateTime expires, string? ua, string? ip);
        Task<bool> IsRefreshTokenValidAsync(Guid userId, string token);
        Task<bool> RevokeRefreshTokenAsync(Guid userId, string token);
    }
}
