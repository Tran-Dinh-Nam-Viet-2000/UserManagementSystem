using System.ComponentModel.DataAnnotations.Schema;
using UMS.Shared.Domain.Base;

namespace UMS.Users.Domain.Entities
{
    [Table("Profile")]
    public class Profile : BaseEntity
    {
        public string? FullName { get; set; }
        public string? GoogleAccountId { get; set; }

        // Relationship with User
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
