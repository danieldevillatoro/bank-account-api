using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Connection;
using Bank_Accounts_API_internal.CORE.Interface.Models.Configuration;
using Bank_Accounts_API_internal.CORE.Model.Configuration;
using Bank_Accounts_API_internal.CORE.Model.Response;
using Microsoft.Extensions.Options;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Repositories
{
    public class BankAccountCallSPRepository : IBankAccountCallSPRepository
    {
        private readonly ResponseBD _responseBD;
        private DBModel _notificationDb;
        private readonly IDBService _dbService;
        private readonly string _connectionString;
        private readonly IConfigurationService _configurationService;
        private readonly ILogService _logService;
        private readonly IWritableOptionsService<Connection> _writableConfigurationBD;
        private readonly ConfigurationMessages _messagesDefault;


        public BankAccountCallSPRepository(
           ILogService logService,
           IConfigurationService configurationService,
           IWritableOptionsService<Connection> configurationBD,
           IOptions<ConfigurationMessages> messagesDefault,
           IDBService dbService
       )
        {
            _logService = logService;
            _configurationService = configurationService;
            _writableConfigurationBD = configurationBD;
            _messagesDefault = messagesDefault.Value;
            _dbService = dbService;


            InitConfiguration();
            _connectionString = $"Server={_notificationDb.Server};Database={_notificationDb.Name};" +
                               $"User Id={_notificationDb.User};Password={_notificationDb.Password}; TrustServerCertificate=True";

            _responseBD = new ResponseBD();
        }

        private void InitConfiguration()
        {
            _notificationDb = _configurationService.Get<Connection>(ConfigurationSection.ConnectionStrings).BankAccount;
        }
        public async Task<ResponseBD> CallSP(string sp, Dictionary<string, object> parameters) => await _dbService.ExecSpAsync(_connectionString, _notificationDb.TimeOut, sp, parameters);
        public async Task<ResponseBD> CallSPData(string sp, Dictionary<string, object> parameters) => await _dbService.ExecSpDataAsync(_connectionString, _notificationDb.TimeOut, sp, parameters);

    }
}
