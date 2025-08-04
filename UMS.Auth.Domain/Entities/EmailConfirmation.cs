using UMS.Shared.Domain.Base;
using UMS.Users.Domain.Entities;

namespace UMS.Auth.Domain.Entities
{
    public class EmailConfirmation : BaseEntity
    {
        public string Token { get; set; }
        public bool IsUsed { get; set; }
        public DateTime ExpireAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
