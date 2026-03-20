using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AirLine.Domain.Entities
{
    [Table("Roles")]
    public class Role
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required,MaxLength(50)]
        public string Name {get;set;}= null!;

        [MaxLength(250)]
        public string Description {get;set;}= null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        ICollection<UserRole> UserRoles {get;set;}= null!;
        public ICollection<RolePermission> RolePermissions { get; set; }= null!;
    }
}