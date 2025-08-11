using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;

namespace Bank_Accounts_API_internal.CORE.Interface.Models
{
    public interface IBankAccountRepository
    {
        Task<ResponseAPI<List<BankAccountTransfer>>> GetAccountsCreateTransferAsync(BankAccountTransferRequest request);
        Task<ResponseAPI<List<BankAccountUser>>> GetAccountsUserAsync(BankAccountUserRequest request);
        Task<ResponseAPI<List<BankAccountTransactions>>> GetTransactionsAsync(BankAccountTransactionRequest request);
    }
}
