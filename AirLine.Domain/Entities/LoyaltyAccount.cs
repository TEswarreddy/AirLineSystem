using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AirLine.Domain.Entities
{
    [Table("LoyaltyAccounts")]
    public class LoyaltyAccount
    {
        [Key]
        public Guid Id {get;set;}=Guid.NewGuid();

        [Required]
        public Guid UserId {get;set;}

        [Required]
        public string LoyaltyNumber {get;set;}= null!;

        public int PointsBalance {get;set;} =0;

        public string TierLevel {get;set;}="silver";

        public decimal TotalSpentAmount { get; set; } = 0;
        public int TotalFlights { get; set; } = 0;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        

        [ForeignKey(nameof(UserId))]
        public User User {get;set;}= null!;

    }
}