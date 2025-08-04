using UMS.Auth.Application.Request;
using UMS.Auth.Application.Response;
using UMS.Shared.Common.Responses;

namespace UMS.Auth.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<BaseResponse> AddUserAsync(RegisterRequest registerRequest);
        Task<BaseResponse> VerificationEmail(string token);
        Task<LoginResponse> LoginAsync(LoginRequest loginRequest);
    }
}
