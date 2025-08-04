using System.ComponentModel.DataAnnotations.Schema;

namespace UMS.Roles.Domain.Entities
{
    [Table("Permission")]
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
