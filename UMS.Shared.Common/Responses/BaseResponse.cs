namespace UMS.Shared.Common.Responses
{
    public class BaseResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public static BaseResponse Ok(string? message)
        {
            return new()
            {
                Success = true,
                Message = message
            };
        }

        public static BaseResponse Fail(string? message) 
        {
            return new()
            {
                Success = false,
                Message = message
            };
        }

        //public static BaseResponse AuthOk(string? message, string? token)
        //{
        //    return new()
        //    {
        //        Success = false,
        //        Message = message,
        //        Token = token
        //    };
        //}
    }
}
