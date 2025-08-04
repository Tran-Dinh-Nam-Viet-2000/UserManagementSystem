using System.Reflection.Metadata.Ecma335;

namespace UMS.Shared.Common.Constants
{
    public static class Messages
    {
        /// <summary>
        /// Common message for the system
        /// </summary>
        public static class Common
        {
            public const string NotFoundData = "The data does not exist.";
            public const string VerificationEmailSuccess = "Email verification successful.";
            public const string VerificationEmailFail = "Email verification failed.";
            public static string AddSuccess(string? name) => $"{name} added successfully.";
            public static string GetSuccess(string? name) => $"{name} got successfully.";
            public static string UpdateSuccess(string? name) => $"{name} updated successfully.";
            public static string DeleteSuccess(string? name) => $"{name} deleted successfully.";
        }

        /// <summary>
        /// Messages for auth
        /// </summary>
        public static class Auth
        {
            public const string EmailExist = "The email already exist.";
            public const string EmailNotExist = "The email does not exist.";
            public const string EmailNotVerify = "The email do not verify.";
            public const string LoginSuccess = "Login successfully.";
            public const string PasswordFail = "Invalid password.";
        }
    }
}
