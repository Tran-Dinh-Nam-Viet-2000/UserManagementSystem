using System.ComponentModel.DataAnnotations.Schema;
using UMS.Admins.Domain.Entities;
using UMS.Shared.Domain.Base;

namespace UMS.Admins.Domain.Entites
{
    [Table("Admin")]
    public class Admin : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash {  get; set; }

        ICollection<AdminRole> AdminRoles = new List<AdminRole>();
    }
}
