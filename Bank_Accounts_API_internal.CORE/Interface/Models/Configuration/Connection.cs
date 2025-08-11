namespace Bank_Accounts_API_internal.CORE.Interface.Models.Configuration
{
    public class Connection
    {
        public DBModel BankAccount { get; set; }
    }

    public class DBModel
    {
        public string Server { get; set; }
        public string Name { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public int TimeOut { get; set; }
    }
}
