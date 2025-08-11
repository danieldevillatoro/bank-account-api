namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class AuthResponse
    {
        public string AccessToken { get; set; }
        public DateTime AccessTokenExpires { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpires { get; set; }
        public Guid UserId { get; set; } // útil en el client

        public AuthResponse() { }

        public AuthResponse(Guid userId, string access, DateTime accessExp, string refresh, DateTime refreshExp)
        {
            UserId = userId;
            AccessToken = access;
            AccessTokenExpires = accessExp;
            RefreshToken = refresh;
            RefreshTokenExpires = refreshExp;
        }
    }

}
