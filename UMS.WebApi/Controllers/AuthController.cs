using Microsoft.AspNetCore.Mvc;
using UMS.Auth.Application.Request;
using UMS.Auth.Application.Response;
using UMS.Auth.Application.Services.Interfaces;
using UMS.Shared.Common.Constants;
using UMS.Shared.Common.Responses;

namespace UMS.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Register a account
        /// </summary>
        /// <param name="registerRequest"></param>
        /// <returns></returns>
        [HttpPost("register-account")]
        public async Task<BaseResponse> RegisterAccount(RegisterRequest registerRequest)
        {
            var register = await _authService.AddUserAsync(registerRequest);
            if (!register.Success)
            {
                return BaseResponse.Fail(register.Message);
            }

            return BaseResponse.Ok(Messages.Common.AddSuccess(registerRequest.Email));
        }

        /// <summary>
        /// Verification email after the user created a account
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        [HttpPost("verification-account")]
        public async Task<BaseResponse> VerificationAccount(string token)
        {
            var verify = await _authService.VerificationEmail(token);
            if (!verify.Success) return BaseResponse.Fail(Messages.Common.VerificationEmailFail);

            return verify;
        }

        /// <summary>
        /// Implement feature login
        /// </summary>
        /// <param name="loginRequest"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            var login = await _authService.LoginAsync(loginRequest);
            return login;
        }
    }
}
