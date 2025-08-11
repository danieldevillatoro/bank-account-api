namespace Bank_Accounts_API_internal.CORE.Model.Request
{
    public class BankAccountTransferRequest
    {
        public string UserId { get; set; }
        public string FromAccountId { get; set; }
        public string ToAccountId { get; set; }
        public string Amount { get; set; }
        public string Note { get; set; }
    }
}
