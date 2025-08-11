using Bank_Accounts_API_internal.CORE.Enum;

namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface ILogService
    {
        void SaveLogApp(string message, LogType logType);
    }
}
