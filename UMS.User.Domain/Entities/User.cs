using System.ComponentModel.DataAnnotations.Schema;
using UMS.Shared.Domain.Base;

namespace UMS.Users.Domain.Entities
{
    [Table("User")]
    public class User : BaseEntity
    {
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsEmailConfirmed { get; set; } = false;

        // Relationship with Profile and UserRole
        public Profile Profile { get; set; }
        ICollection<UserRole> UserRoles = new List<UserRole>();
    }
}
