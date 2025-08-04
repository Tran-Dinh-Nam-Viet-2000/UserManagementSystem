using UMS.Users.Domain.Entities;

namespace UMS.Users.Application.Services.Interface
{
    public interface IUserService
    {
        Task<List<User>> GetUsersAsync();
        Task<User?> GetUserAsync(int id);
    }
}
