using Bank_Accounts_API_internal.CORE.Enum;
using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Models;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bank_Accounts_API_Internal.Controllers
{
    public class HomeController : Controller
    {

        private readonly IBankAccountService _service;
        private readonly ILogger<HomeController> _logger;
        private readonly ILogService _logService;
        public HomeController(ILogger<HomeController> logger, IBankAccountService service, ILogService logService)
        {
            _logger = logger;
            _service = service;
            _logService = logService;
        }


        [Route("GetAccountsUserAsync"), HttpPost]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ResponseAPI<List<BankAccountUser>>>> GetAccountsUserAsync([FromBody] BankAccountUserRequest request)
        {
            ResponseAPI<List<BankAccountUser>> response = new ResponseAPI<List<BankAccountUser>>();
            try
            {
                response = await _service.GetAccountsUserAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetAccountsUserAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return response;
        }



        [Route("GetTransactionsAsync"), HttpPost]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ResponseAPI<List<BankAccountTransactions>>>> GetTransactionsAsync([FromBody] BankAccountTransactionRequest request)
        {
            ResponseAPI<List<BankAccountTransactions>> response = new ResponseAPI<List<BankAccountTransactions>>();
            try
            {
                response = await _service.GetTransactionsAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetTransactionsAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return response;
        }



        [Route("GetAccountsCreateTransferAsync"), HttpPost]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ResponseAPI<List<BankAccountTransfer>>>> GetAccountsCreateTransferAsync([FromBody] BankAccountTransferRequest request)
        {
            ResponseAPI<List<BankAccountTransfer>> response = new ResponseAPI<List<BankAccountTransfer>>();
            try
            {
                response = await _service.GetAccountsCreateTransferAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetAccountsCreateTransferAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return response;
        }


    }
}
