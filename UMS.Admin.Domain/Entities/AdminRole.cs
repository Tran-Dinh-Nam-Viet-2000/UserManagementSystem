using System.ComponentModel.DataAnnotations.Schema;
using UMS.Admins.Domain.Entites;
using UMS.Roles.Domain.Entities;

namespace UMS.Admins.Domain.Entities
{
    [Table("AdminRole")]
    public class AdminRole
    {
        public int AdminId { get; set; }
        public int RoleId { get; set; }
        public Admin Admin { get; set; }
        public Role Role { get; set; }
    }
}
