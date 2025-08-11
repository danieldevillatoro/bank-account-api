using Microsoft.AspNetCore.Mvc;
using Bank_Accounts_API_internal.CORE.Interface.Security;
using Bank_Accounts_API_internal.CORE.Model.Response;
using Microsoft.AspNetCore.Mvc;
using Bank_Accounts_API_internal.CORE.Model.Request;

namespace Bank_Accounts_API_Internal.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var ua = Request.Headers.UserAgent.ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var data = await _auth.RegisterAsync(req, ua, ip);
            var resp = new ResponseAPI<AuthResponse>
            {
                Data = data,
                ResponseCode = ResponseCode.Success,
                DescriptionResponseCode = "OK"
            };
            return Ok(resp);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var ua = Request.Headers.UserAgent.ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var data = await _auth.LoginAsync(req, ua, ip);
            return Ok(new ResponseAPI<AuthResponse> { Data = data, ResponseCode = ResponseCode.Success, DescriptionResponseCode = "OK" });
        }

        public record RefreshRequest(Guid UserId, string RefreshToken);

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
        {
            var ua = Request.Headers.UserAgent.ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var data = await _auth.RefreshAsync(req.UserId, req.RefreshToken, ua, ip);
            return Ok(new ResponseAPI<AuthResponse> { Data = data, ResponseCode = ResponseCode.Success, DescriptionResponseCode = "OK" });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshRequest req)
        {
            await _auth.LogoutAsync(req.UserId, req.RefreshToken);
            return Ok(new ResponseAPI<object> { Data = null, ResponseCode = ResponseCode.Success, DescriptionResponseCode = "OK" });
        }
    }

}
