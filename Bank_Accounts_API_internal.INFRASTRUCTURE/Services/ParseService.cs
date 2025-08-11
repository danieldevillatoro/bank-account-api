using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Newtonsoft.Json;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Services
{
    public class ParseService : IParseService
    {
        public T Deserealize<T>(string model) => JsonConvert.DeserializeObject<T>(model);
        public string Serialize(object model) => JsonConvert.SerializeObject(model);
    }
}
