using System.Data;

namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class ResponseBD : BaseResponse
    {
        public DataTable Data { get; set; }
    }
}
