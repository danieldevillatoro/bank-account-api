namespace Bank_Accounts_API_internal.CORE.Model.Request
{
    public class BankAccountTransactionRequest
    {
        public string AccountId { get; set; }
        public string Page { get; set; }
        public string PageSize { get; set; }
    }
}
