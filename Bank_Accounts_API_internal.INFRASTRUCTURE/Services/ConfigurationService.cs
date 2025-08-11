using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Microsoft.Extensions.Configuration;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly IConfiguration _configuration;
        public ConfigurationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public T Get<T>(string section) => _configuration.GetSection(section).Get<T>();
    }
}
