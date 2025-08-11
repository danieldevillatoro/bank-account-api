namespace Bank_Accounts_API_internal.CORE.Model.Request
{
    public class UserRow
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public byte[] PasswordHash { get; set; } = default!;
        public byte[] PasswordSalt { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
