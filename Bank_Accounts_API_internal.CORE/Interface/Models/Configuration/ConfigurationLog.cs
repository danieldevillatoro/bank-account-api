namespace Bank_Accounts_API_internal.CORE.Interface.Models.Configuration
{
    public class ConfigurationLog
    {
        public string NameFile { get; set; } = "log.txt";
        public string Path { get; set; } = "Log";
        public static string Date => DateTime.Now.ToString("dd-MM-yyyy");
    }
}
