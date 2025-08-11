using Bank_Accounts_API_internal.CORE.Model.Response;
using System.Data;

namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface IDBService
    {
        Task<ResponseBD> ExecSpAsync(string cs, int timeout, string sp, IDictionary<string, object> parameters);
        Task<ResponseBD> ExecSpDataAsync(string cs, int timeout, string sp, IDictionary<string, object> parameters);
    }
}
