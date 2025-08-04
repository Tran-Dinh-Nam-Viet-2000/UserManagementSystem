using System.ComponentModel.DataAnnotations.Schema;
using UMS.Shared.Domain.Base;
using UMS.Users.Domain.Entities.User;

namespace UMS.Profile.Domain
{
    [Table("Profile")]
    public class Profile : BaseEntity
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? GoogleAccountId { get; set; }
        public User User { get; set; }
    }
}
