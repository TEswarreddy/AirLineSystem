using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AirLine.Domain.Entities
{
    [Table("LoyaltyTiers")]
    public class LoyaltyTier
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required]
        public string Name { get; set; }= null!;

       
        public decimal Multiplier { get; set; }

        
        public decimal MinSpent { get; set; }

        
        public int MinFlights { get; set; }

    }
}