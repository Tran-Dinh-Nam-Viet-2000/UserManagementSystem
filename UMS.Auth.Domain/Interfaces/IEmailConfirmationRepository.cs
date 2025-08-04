using UMS.Auth.Domain.Entities;

namespace UMS.Auth.Domain.Interfaces
{
    public interface IEmailConfirmationRepository
    {
        Task CreateTokenAsync(EmailConfirmation emailConfirmation);
        Task<EmailConfirmation?> GetByTokenAsync(string token);
        Task MarkAsTokenAsync(int id);
    }
}
