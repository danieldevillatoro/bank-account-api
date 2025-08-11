namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface IConfigurationService
    {
        T Get<T>(string section);
    }
}
