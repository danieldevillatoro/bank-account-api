namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface IParseService
    {
        T Deserealize<T>(string model);
        string Serialize(object model);
    }
}
