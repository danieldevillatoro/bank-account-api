using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface IHttpService
    {
        Task<HttpServiceResponse<T>> POST<T>(HttpServiceRequest request);
    }
}
