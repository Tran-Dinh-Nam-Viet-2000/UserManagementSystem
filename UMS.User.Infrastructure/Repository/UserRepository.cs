using Microsoft.EntityFrameworkCore;
using UMS.Infrastructure.Database;
using UMS.Users.Domain.Entities;
using UMS.Users.Domain.Interface;

namespace UMS.Users.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Add a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task AddUserAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
        }

        /// <summary>
        /// Check email exists
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<bool> IsExistsEmail(string email)
        {
            var isExists = await _dbContext.Users.AnyAsync(u => u.Email == email);
            return isExists;
        }

        /// <summary>
        /// Get data by name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<User?> GetByNameAsync(string name)
        {
            var data = await _dbContext.Users.FirstOrDefaultAsync(n => n.Email == name);
            return data;
        }
    }
}
