namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class BankAccountUser
    {
        public string Id { get; set; }
        public string AccountNumber { get; set; }
        public string Alias { get; set; }
        public string Currency { get; set; }
        public string Balance { get; set; }
        public string CreateDatetime { get; set; }
    }
}
