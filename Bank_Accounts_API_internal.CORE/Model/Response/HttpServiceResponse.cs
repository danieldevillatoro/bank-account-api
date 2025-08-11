namespace Bank_Accounts_API_internal.CORE.Model.Response
{
    public class HttpServiceResponse<T>
    {
        public int StatusCode { get; set; }
        public T Data { get; set; }
        public string Description { get; set; } = string.Empty;
    }
    public class HttpServiceResponse_<T> : BaseResponse
    {
        public T Data { get; set; }
    }
}
