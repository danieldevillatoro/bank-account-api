using Bank_Accounts_API_internal.CORE.Enum;
using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Models.Configuration;
using Bank_Accounts_API_internal.CORE.Model.Configuration;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;
using Microsoft.Extensions.Options;
using System.Text;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Services
{
    public class HttpService : IHttpService
    {

        private readonly IParseService _parseService;
        private readonly ILogService _logService;
        private readonly ConfigurationMessages _configurationMessages;
        private readonly ConfigurationWeb _configurationWeb;

        public HttpService(IParseService parseService, ILogService logService, IOptions<ConfigurationMessages> messagesDefault, IOptions<ConfigurationWeb> configurationWeb)
        {
            _parseService = parseService;
            _logService = logService;
            _configurationMessages = messagesDefault.Value;
            _configurationWeb = configurationWeb.Value;
        }

        public async Task<HttpServiceResponse<T>> POST<T>(HttpServiceRequest request)
        {
            HttpServiceResponse<T> response = new(); HttpClient httpClient; httpClient = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; }
            }
            )
            {
                BaseAddress = request.Url
            };
            foreach (KeyValuePair<string, string> result in request.Headers)
            {
                httpClient.DefaultRequestHeaders.Add(result.Key, result.Value);
            }
            StringContent content = new(request.Body, Encoding.UTF8, "application/json");
            using var responseAPI = await httpClient.PostAsync($"{request.Method}", content);
            string apiResponseString = await responseAPI.Content.ReadAsStringAsync();
            response.StatusCode = (int)responseAPI.StatusCode;
            if (responseAPI.IsSuccessStatusCode) response.Data = _parseService.Deserealize<T>(apiResponseString);
            else
            {
                _logService.SaveLogApp($"[POST - HTTP CODE {response.StatusCode}] {apiResponseString}", LogType.Error);
                response.Description = apiResponseString;
            }
            return response;
        }
    }
}
