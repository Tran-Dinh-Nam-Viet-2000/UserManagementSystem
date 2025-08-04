using UMS.Users.Domain.Entities;

namespace UMS.Users.Domain.Interface
{
    public interface IUserRepository
    {
        Task<bool> IsExistsEmail(string email);
        Task AddUserAsync(User user);
        Task<User?> GetByNameAsync(string name);
    }
}
