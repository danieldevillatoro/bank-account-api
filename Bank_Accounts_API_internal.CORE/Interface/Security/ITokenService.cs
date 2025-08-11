using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Accounts_API_internal.CORE.Interface.Security
{

    public interface ITokenService
    {
        string CreateAccessToken(Guid userId, string email);
        string CreateRefreshToken();
        DateTime GetAccessExpiry();
        DateTime GetRefreshExpiry();
    }
}
