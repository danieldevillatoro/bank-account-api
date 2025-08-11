using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Interface.Connection
{
    public interface IBankAccountCallSPRepository
    {
        Task<ResponseBD> CallSP(string sp, Dictionary<string, dynamic> parameters);
        Task<ResponseBD> CallSPData(string sp, Dictionary<string, dynamic> parameters);
    }
}
