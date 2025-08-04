using UMS.Shared.Application.Interface;
using UMS.Users.Application.Services.Interface;
using UMS.Users.Domain.Entities;

namespace UMS.Users.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IBaseRepository<User> _baseRepository;

        public UserService(IBaseRepository<User> baseRepository)
        {
            _baseRepository = baseRepository;
        }

        public async Task<User?> GetUserAsync(int id)
        {
            return await _baseRepository.GetById(id);
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await _baseRepository.GetAll();
        }
    }
}
