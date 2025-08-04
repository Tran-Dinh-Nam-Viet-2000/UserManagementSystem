using Microsoft.EntityFrameworkCore;
using UMS.Auth.Domain.Entities;
using UMS.Auth.Domain.Interfaces;
using UMS.Infrastructure.Database;

namespace UMS.Auth.Infrastructure
{
    public class EmailConfirmationRepository : IEmailConfirmationRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public EmailConfirmationRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Create data for EmailConfirmation table
        /// </summary>
        /// <param name="emailConfirmation"></param>
        /// <returns></returns>
        public async Task CreateTokenAsync(EmailConfirmation emailConfirmation)
        {
            await _dbContext.EmailConfirmation.AddAsync(emailConfirmation);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Set IsUsed to true when the user successfully authenticates the account
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task MarkAsTokenAsync(int id)
        {
            var token = await _dbContext.EmailConfirmation.FindAsync(id);
            if (token != null)
            {
                token.IsUsed = true;
                await _dbContext.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Finding a data in EmailConfirmation table
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<EmailConfirmation?> GetByTokenAsync(string token)
        {
            return await _dbContext.EmailConfirmation.FirstOrDefaultAsync(n => n.Token == token && !n.IsUsed && n.ExpireAt > DateTime.Now);
        }
    }
}
