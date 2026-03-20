using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Domain.Entities
{
    [Table("Permissions")]
    public class Permission 
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [MaxLength(100)]
        public string Name {get;set;}= null!;

        [MaxLength(250)]
        public string Description{get;set;}= null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<RolePermission> RolePermissions { get; set; }= null!;

    }
}
