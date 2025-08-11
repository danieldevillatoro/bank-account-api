namespace Bank_Accounts_API_internal.CORE.Model.Request
{
    public class BankAccountUserRequest
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string FullName { get; set; }
        public string IsActive { get; set; }
        public string CreateDatetime { get; set; }
    }
}
