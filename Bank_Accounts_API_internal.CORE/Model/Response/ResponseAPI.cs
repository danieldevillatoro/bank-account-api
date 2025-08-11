namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class ResponseAPI<T> : BaseResponse
    {
        public T Data { get; set; }
    }
}
