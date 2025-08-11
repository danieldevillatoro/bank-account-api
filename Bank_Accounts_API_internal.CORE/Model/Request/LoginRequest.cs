namespace Bank_Accounts_API_internal.CORE.Model.Request
{
    public class LoginRequest
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
    }

}
