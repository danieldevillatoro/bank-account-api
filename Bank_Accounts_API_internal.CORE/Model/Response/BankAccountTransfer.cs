namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class BankAccountTransfer
    {
        public string TransferId { get; set; }
        public string FromAccountId { get; set; }
        public string ToAccountId { get; set; }
        public string Amount { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
    }
}
