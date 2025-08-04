using UMS.Shared.Common.Responses;

namespace UMS.Auth.Application.Response
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token {  get; set; }
        public string? RefreshToken {  get; set; }

        public static LoginResponse Ok(string? message, string? token, string refreshToken)
        {
            return new()
            {
                Success = true,
                Message = message,
                Token = token,
                RefreshToken = refreshToken
            };
        }

        public static LoginResponse Fail(string? message)
        {
            return new()
            {
                Success = false,
                Message = message
            };
        }
    }
}
