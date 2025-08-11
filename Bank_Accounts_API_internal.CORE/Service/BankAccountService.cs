using Bank_Accounts_API_internal.CORE.Enum;
using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Models;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Service
{
    public class BankAccountService : IBankAccountService
    {

        private readonly IBankAccountRepository _repository;


        private readonly ILogService _logService;

        public BankAccountService(ILogService logService, IBankAccountRepository repository)
        {
            _logService = logService;
            _repository = repository;
        }


        public async Task<ResponseAPI<List<BankAccountUser>>> GetAccountsUserAsync(BankAccountUserRequest request)
        {
            ResponseAPI<List<BankAccountUser>> responseAPI = new ResponseAPI<List<BankAccountUser>>();
            try
            {
                responseAPI = await _repository.GetAccountsUserAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetAccountsUserAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return responseAPI;

        }

        public async Task<ResponseAPI<List<BankAccountTransactions>>> GetTransactionsAsync(BankAccountTransactionRequest request)
        {
            ResponseAPI<List<BankAccountTransactions>> responseAPI = new ResponseAPI<List<BankAccountTransactions>>();
            try
            {
                responseAPI = await _repository.GetTransactionsAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetTransactionsAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return responseAPI;

        }


        public async Task<ResponseAPI<List<BankAccountTransfer>>> GetAccountsCreateTransferAsync(BankAccountTransferRequest request)
        {
            ResponseAPI<List<BankAccountTransfer>> responseAPI = new ResponseAPI<List<BankAccountTransfer>>();
            try
            {
                responseAPI = await _repository.GetAccountsCreateTransferAsync(request);
            }
            catch (Exception ex)
            {
                _logService.SaveLogApp($"[{nameof(GetAccountsCreateTransferAsync)} - {nameof(Exception)}] {ex.Message}|{ex.StackTrace}", LogType.Error);
            }
            return responseAPI;

        }
    }
}
