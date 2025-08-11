using Bank_Accounts_API_internal.CORE.Interface.Security;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Service.Security
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly ITokenService _tokens;

        public AuthService(IAuthRepository repo, ITokenService tokens)
        { _repo = repo; _tokens = tokens; }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest req, string? ua, string? ip)
        {
            if (await _repo.EmailExistsAsync(req.Email))
                throw new InvalidOperationException("Email ya existe.");

            var (hash, salt) = PasswordHasher.Hash(req.Password);
            var userId = await _repo.CreateUserAsync(req.Email, hash, salt, req.FullName);

            var access = _tokens.CreateAccessToken(userId, req.Email);
            var refresh = _tokens.CreateRefreshToken();
            await _repo.SaveRefreshTokenAsync(userId, refresh, _tokens.GetRefreshExpiry(), ua, ip);

            return new AuthResponse(userId, access, _tokens.GetAccessExpiry(), refresh, _tokens.GetRefreshExpiry());
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest req, string? ua, string? ip)
        {
            var user = await _repo.GetUserByEmailAsync(req.Email)
                       ?? throw new UnauthorizedAccessException("Credenciales inválidas.");

            if (!user.IsActive) throw new UnauthorizedAccessException("Usuario inactivo.");
            if (!PasswordHasher.Verify(req.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var access = _tokens.CreateAccessToken(user.UserId, user.Email);
            var refresh = _tokens.CreateRefreshToken();
            await _repo.SaveRefreshTokenAsync(user.UserId, refresh, _tokens.GetRefreshExpiry(), ua, ip);

            return new AuthResponse(user.UserId, access, _tokens.GetAccessExpiry(), refresh, _tokens.GetRefreshExpiry());
        }

        public async Task<AuthResponse> RefreshAsync(Guid userId, string refreshToken, string? ua, string? ip)
        {
            if (!await _repo.IsRefreshTokenValidAsync(userId, refreshToken))
                throw new UnauthorizedAccessException("Refresh token inválido o expirado.");

            // Rotación
            await _repo.RevokeRefreshTokenAsync(userId, refreshToken);

            var access = _tokens.CreateAccessToken(userId, "");
            var newRefresh = _tokens.CreateRefreshToken();
            await _repo.SaveRefreshTokenAsync(userId, newRefresh, _tokens.GetRefreshExpiry(), ua, ip);

            return new AuthResponse(userId, access, _tokens.GetAccessExpiry(), newRefresh, _tokens.GetRefreshExpiry());
        }

        public Task LogoutAsync(Guid userId, string refreshToken)
            => _repo.RevokeRefreshTokenAsync(userId, refreshToken);
    }
}
