using Bank_Accounts_API_internal.CORE.Enum;
using Bank_Accounts_API_internal.CORE.Interface.Configuration;
using Bank_Accounts_API_internal.CORE.Interface.Connection;
using Bank_Accounts_API_internal.CORE.Interface.Security;
using Bank_Accounts_API_internal.CORE.Model.Request;
using Bank_Accounts_API_internal.CORE.Model.Response;
using System.Data;

namespace Bank_Accounts_API_internal.INFRASTRUCTURE.Repositories.Security
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IBankAccountCallSPRepository _sp;
        private readonly ILogService _log;

        private const string SP_EmailExists = "dbo.sp_User_EmailExists";
        private const string SP_UserCreate = "dbo.sp_User_Create";
        private const string SP_UserByEmail = "dbo.sp_User_GetByEmail";
        private const string SP_RefreshSave = "dbo.sp_Refresh_Save";
        private const string SP_RefreshValid = "dbo.sp_Refresh_IsValid";
        private const string SP_RefreshRevoke = "dbo.sp_Refresh_Revoke";

        public AuthRepository(IBankAccountCallSPRepository sp, ILogService log)
        { _sp = sp; _log = log; }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var p = new Dictionary<string, object> { { "@Email", email } };
            var r = await _sp.CallSPData(SP_EmailExists, p);
            if (r.ResponseCode != ResponseCode.Success || r.Data == null || r.Data.Rows.Count == 0) return false;
            var v = r.Data.Rows[0].Table.Columns.Contains("EXISTS_EMAIL") ? r.Data.Rows[0]["EXISTS_EMAIL"] : 0;
            return Convert.ToInt32(v) == 1;
        }

        public async Task<Guid> CreateUserAsync(string email, byte[] hash, byte[] salt, string fullName)
        {
            var id = Guid.NewGuid();
            var p = new Dictionary<string, object>
        {
            { "@Id", id },
            { "@Email", email },
            { "@PasswordHash", hash },
            { "@PasswordSalt", salt },
            { "@FullName", fullName }
        };
            var r = await _sp.CallSPData(SP_UserCreate, p);
            if (r.ResponseCode != ResponseCode.Success)
                throw new InvalidOperationException($"sp_User_Create: {r.DescriptionResponseCode}");
            return id;
        }

        public async Task<UserRow?> GetUserByEmailAsync(string email)
        {
            var p = new Dictionary<string, object> { { "@Email", email } };
            var r = await _sp.CallSPData(SP_UserByEmail, p);
            if (r.ResponseCode != ResponseCode.Success || r.Data == null || r.Data.Rows.Count == 0) return null;

            var dr = r.Data.Rows[0];
            return new UserRow
            {
                UserId = dr.Table.Columns.Contains("USER_ID") ? dr.Field<Guid>("USER_ID") : dr.Field<Guid>("ID"),
                Email = dr.Table.Columns.Contains("EMAIL") ? dr.Field<string>("EMAIL")! : string.Empty,
                PasswordHash = dr.Table.Columns.Contains("PASSWORD_HASH") ? dr.Field<byte[]>("PASSWORD_HASH") : dr.Field<byte[]>("PASSWORDHASH"),
                PasswordSalt = dr.Table.Columns.Contains("PASSWORD_SALT") ? dr.Field<byte[]>("PASSWORD_SALT") : dr.Field<byte[]>("PASSWORDSALT"),
                IsActive = dr.Table.Columns.Contains("IS_ACTIVE") ? dr.Field<bool>("IS_ACTIVE") : dr.Field<bool>("ISACTIVE")
            };
        }

        public async Task SaveRefreshTokenAsync(Guid userId, string token, DateTime expires, string? ua, string? ip)
        {
            var p = new Dictionary<string, object>
        {
            { "@UserId", userId },
            { "@Token", token },
            { "@Expires", expires },
            { "@UserAgent", (object?)ua ?? DBNull.Value },
            { "@Ip", (object?)ip ?? DBNull.Value }
        };
            var r = await _sp.CallSPData(SP_RefreshSave, p);
            if (r.ResponseCode != ResponseCode.Success)
                _log.SaveLogApp($"sp_Refresh_Save fallo: {r.DescriptionResponseCode}", LogType.Error);
        }

        public async Task<bool> IsRefreshTokenValidAsync(Guid userId, string token)
        {
            var p = new Dictionary<string, object> { { "@UserId", userId }, { "@Token", token } };
            var r = await _sp.CallSPData(SP_RefreshValid, p);
            return r.ResponseCode == ResponseCode.Success &&
                   r.Data is { Rows.Count: > 0 } &&
                   Convert.ToInt32(r.Data.Rows[0]["IS_VALID"]) == 1;
        }

        public async Task<bool> RevokeRefreshTokenAsync(Guid userId, string token)
        {
            var p = new Dictionary<string, object> { { "@UserId", userId }, { "@Token", token } };
            var r = await _sp.CallSPData(SP_RefreshRevoke, p);
            return r.ResponseCode == ResponseCode.Success &&
                   r.Data is { Rows.Count: > 0 } &&
                   Convert.ToInt32(r.Data.Rows[0]["ROWS_AFFECTED"]) > 0;
        }
    }

}
