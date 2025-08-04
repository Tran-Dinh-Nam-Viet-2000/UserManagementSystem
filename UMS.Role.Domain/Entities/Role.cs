using System.ComponentModel.DataAnnotations.Schema;
using UMS.Shared.Domain.Base;

namespace UMS.Roles.Domain.Entities
{
    [Table("Role")]
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public ICollection<RolePermission> RolePermissions = new List<RolePermission>();
    }
}
