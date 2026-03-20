using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Domain.Entities
{
    [Table("RolePermissions")]
    public class RolePermission
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid RoleId { get; set; }

        public Guid PermissionId { get; set; }


        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; }= null!;

        [ForeignKey(nameof(PermissionId))]
        public Permission Permission { get; set; }= null!;
    }
}