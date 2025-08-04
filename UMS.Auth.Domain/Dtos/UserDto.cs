using UMS.Users.Domain.Entities;

namespace UMS.Auth.Domain.Dtos
{
    public class UserDto
    {
        public string Email { get; set; }

        // Relationship with Profile and UserRole
        public Profile Profile { get; set; }
        ICollection<UserRole> UserRoles = new List<UserRole>();
    }
}
