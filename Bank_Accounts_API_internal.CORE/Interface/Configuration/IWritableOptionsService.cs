using Microsoft.Extensions.Options;

namespace Bank_Accounts_API_internal.CORE.Interface.Configuration
{
    public interface IWritableOptionsService<out T> : IOptions<T> where T : class, new()
    {
        void Update(Action<T> applyChanges);
    }
}
