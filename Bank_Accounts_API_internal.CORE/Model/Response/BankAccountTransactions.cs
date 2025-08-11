namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class BankAccountTransactions
    {
        public string Id { get; set; }
        public string AccountId { get; set; }
        public string Type { get; set; }
        public string Amount { get; set; }
        public string Description { get; set; }
        public string BalanceAfter { get; set; }
        public string CreateDatetime { get; set; }
    }
}
