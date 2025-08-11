using Bank_Accounts_API_internal.CORE.Enum;
using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Connection;
using Bank_Accounts_API_internal.CORE.Interface.Models;
using Bank_Accounts_API_internal.CORE.Model.Configuration;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;
using Microsoft.Extensions.Options;
using System.Data;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Repositories
{
    public class BankAccountRepository : IBankAccountRepository
    {
        private readonly Dictionary<string, dynamic> _bdParameters;
        private ResponseBD _responseBD;
        private readonly IBankAccountCallSPRepository bankAccountCallSPRepository;
        private string sp_GetAccountsUser = "sp_GetAccountsUser";
        private string sp_GetTransactions = "sp_GetTransactions";
        private string sp_CreateTransfer = "sp_CreateTransfer";
        private readonly ILogService _logService;
        private readonly ConfigurationMessages _messagesDefault;
        public BankAccountRepository(ILogService logService, IConfigurationService configurationService, IOptions<ConfigurationMessages> messagesDefault, IBankAccountCallSPRepository _bankAccountCallSPRepository)
        {
            _bdParameters = new Dictionary<string, dynamic>();
            _messagesDefault = messagesDefault.Value;
            _logService = logService;
            bankAccountCallSPRepository = _bankAccountCallSPRepository;
        }

        public async Task<ResponseAPI<List<BankAccountUser>>> GetAccountsUserAsync(BankAccountUserRequest request)
        {
            _bdParameters.Clear();
            ResponseAPI<List<BankAccountUser>> responseAPI = new();
            List<BankAccountUser> paramss = new();

            try
            {
                _bdParameters.Clear();
                _bdParameters.Add("@UserId", request.Id);
                _responseBD = await bankAccountCallSPRepository.CallSPData(sp_GetAccountsUser, _bdParameters);
                responseAPI.ResponseCode = _responseBD.ResponseCode;

                if (_responseBD.ResponseCode != ResponseCode.Success)
                {
                    _logService.SaveLogApp($"[{nameof(GetAccountsUserAsync)} - Exception] {_responseBD.ResponseCode} | {_responseBD.DescriptionResponseCode}",
                        LogType.Information);
                    responseAPI.ResponseCode = _responseBD.ResponseCode;
                    responseAPI.DescriptionResponseCode = _responseBD.DescriptionResponseCode;
                    return responseAPI;
                }

                foreach (DataRow dr in _responseBD.Data.Rows)
                {
                    paramss.Add(new BankAccountUser()
                    {

                        Id = dr["ID"] != DBNull.Value ? Convert.ToString(dr["ID"]) : string.Empty,
                        AccountNumber = dr["ACCOUNTNUMBER"] != DBNull.Value ? Convert.ToString(dr["ACCOUNTNUMBER"]) : string.Empty,
                        Alias = dr["ALIAS"] != DBNull.Value ? Convert.ToString(dr["ALIAS"]) : string.Empty,
                        Currency = dr["CURRENCY"] != DBNull.Value ? Convert.ToString(dr["CURRENCY"]) : string.Empty,
                        Balance = dr["BALANCE"] != DBNull.Value ? Convert.ToString(dr["BALANCE"]) : string.Empty,
                        CreateDatetime = dr["CREATE_DATETIME"] != DBNull.Value ? Convert.ToString(dr["CREATE_DATETIME"]) : string.Empty
                    });
                }

                responseAPI.Data = paramss;
                responseAPI.ResponseCode = ResponseCode.Success;
                responseAPI.DescriptionResponseCode = _messagesDefault.SuccesMessage;

            }
            catch (Exception ex)
            {
                responseAPI.ResponseCode = ResponseCode.FatalError;
                responseAPI.DescriptionResponseCode = _messagesDefault.FatalErrorMessage;
                _logService.SaveLogApp($"[{nameof(GetAccountsUserAsync)} - Exception] {ex.Message} | {ex.StackTrace}", LogType.Error);
            }
            finally
            {
                _bdParameters.Clear();
            }
            return responseAPI;
        }
        public async Task<ResponseAPI<List<BankAccountTransfer>>> GetAccountsCreateTransferAsync(BankAccountTransferRequest request)
        {
            _bdParameters.Clear();
            ResponseAPI<List<BankAccountTransfer>> responseAPI = new();
            List<BankAccountTransfer> paramss = new();

            try
            {
                _bdParameters.Clear();
                _bdParameters.Add("@UserId", request.UserId);
                _bdParameters.Add("@FromAccountId", request.FromAccountId);
                _bdParameters.Add("@ToAccountId", request.ToAccountId);
                _bdParameters.Add("@Amount", request.Amount);
                _bdParameters.Add("@Note", request.Note);
                _responseBD = await bankAccountCallSPRepository.CallSPData(sp_CreateTransfer, _bdParameters);
                responseAPI.ResponseCode = _responseBD.ResponseCode;

                if (_responseBD.ResponseCode != ResponseCode.Success)
                {
                    _logService.SaveLogApp($"[{nameof(GetAccountsCreateTransferAsync)} - Exception] {_responseBD.ResponseCode} | {_responseBD.DescriptionResponseCode}",
                        LogType.Information);
                    responseAPI.ResponseCode = _responseBD.ResponseCode;
                    responseAPI.DescriptionResponseCode = _responseBD.DescriptionResponseCode;
                    return responseAPI;
                }

                foreach (DataRow dr in _responseBD.Data.Rows)
                {
                    paramss.Add(new BankAccountTransfer()
                    {

                        TransferId = dr["TRANSFER_ID"] != DBNull.Value ? Convert.ToString(dr["TRANSFER_ID"]) : string.Empty,
                        FromAccountId = dr["FROM_ACCOUNT_ID"] != DBNull.Value ? Convert.ToString(dr["FROM_ACCOUNT_ID"]) : string.Empty,
                        ToAccountId = dr["TO_ACCOUNT_ID"] != DBNull.Value ? Convert.ToString(dr["TO_ACCOUNT_ID"]) : string.Empty,
                        Amount = dr["AMOUNT"] != DBNull.Value ? Convert.ToString(dr["AMOUNT"]) : string.Empty,
                        Note = dr["NOTE"] != DBNull.Value ? Convert.ToString(dr["NOTE"]) : string.Empty,
                        Status = dr["STATUS"] != DBNull.Value ? Convert.ToString(dr["STATUS"]) : string.Empty
                    });
                }

                responseAPI.Data = paramss;
                responseAPI.ResponseCode = ResponseCode.Success;
                responseAPI.DescriptionResponseCode = _messagesDefault.SuccesMessage;

            }
            catch (Exception ex)
            {
                responseAPI.ResponseCode = ResponseCode.FatalError;
                responseAPI.DescriptionResponseCode = _messagesDefault.FatalErrorMessage;
                _logService.SaveLogApp($"[{nameof(GetAccountsCreateTransferAsync)} - Exception] {ex.Message} | {ex.StackTrace}", LogType.Error);
            }
            finally
            {
                _bdParameters.Clear();
            }
            return responseAPI;
        }

        public async Task<ResponseAPI<List<BankAccountTransactions>>> GetTransactionsAsync(BankAccountTransactionRequest request)
        {
            _bdParameters.Clear();
            ResponseAPI<List<BankAccountTransactions>> responseAPI = new();
            List<BankAccountTransactions> paramss = new();

            try
            {
                _bdParameters.Clear();
                _bdParameters.Add("@AccountId", request.AccountId);
                _bdParameters.Add("@Page", request.Page);
                _bdParameters.Add("@PageSize", request.PageSize);
                _responseBD = await bankAccountCallSPRepository.CallSPData(sp_GetTransactions, _bdParameters);
                responseAPI.ResponseCode = _responseBD.ResponseCode;

                if (_responseBD.ResponseCode != ResponseCode.Success)
                {
                    _logService.SaveLogApp($"[{nameof(GetTransactionsAsync)} - Exception] {_responseBD.ResponseCode} | {_responseBD.DescriptionResponseCode}",
                        LogType.Information);
                    responseAPI.ResponseCode = _responseBD.ResponseCode;
                    responseAPI.DescriptionResponseCode = _responseBD.DescriptionResponseCode;
                    return responseAPI;
                }

                foreach (DataRow dr in _responseBD.Data.Rows)
                {
                    paramss.Add(new BankAccountTransactions()
                    {

                        Id = dr["ID"] != DBNull.Value ? Convert.ToString(dr["ID"]) : string.Empty,
                        AccountId = dr["ACCOUNTID"] != DBNull.Value ? Convert.ToString(dr["ACCOUNTID"]) : string.Empty,
                        Amount = dr["AMOUNT"] != DBNull.Value ? Convert.ToString(dr["AMOUNT"]) : string.Empty,
                        BalanceAfter = dr["BALANCEAFTER"] != DBNull.Value ? Convert.ToString(dr["BALANCEAFTER"]) : string.Empty,
                        Description = dr["DESCRIPTION"] != DBNull.Value ? Convert.ToString(dr["DESCRIPTION"]) : string.Empty,
                        Type = dr["TYPE"] != DBNull.Value ? Convert.ToString(dr["TYPE"]) : string.Empty,
                        CreateDatetime = dr["CREATE_DATETIME"] != DBNull.Value ? Convert.ToString(dr["CREATE_DATETIME"]) : string.Empty
                    });
                }

                responseAPI.Data = paramss;
                responseAPI.ResponseCode = ResponseCode.Success;
                responseAPI.DescriptionResponseCode = _messagesDefault.SuccesMessage;

            }
            catch (Exception ex)
            {
                responseAPI.ResponseCode = ResponseCode.FatalError;
                responseAPI.DescriptionResponseCode = _messagesDefault.FatalErrorMessage;
                _logService.SaveLogApp($"[{nameof(GetTransactionsAsync)} - Exception] {ex.Message} | {ex.StackTrace}", LogType.Error);
            }
            finally
            {
                _bdParameters.Clear();
            }
            return responseAPI;
        }

    }


}
