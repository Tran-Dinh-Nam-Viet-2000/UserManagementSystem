using UMS.Users.Domain.Entities;

namespace UMS.Auth.Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string RefreshTokens { get; set; }
        public bool IsUsed { get; set; } = false;
        public bool IsRevoked { get; set; } = false;
        public DateTime ExpireDate { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
