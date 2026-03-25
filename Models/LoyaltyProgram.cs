using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PICKLEZONE.Models
{
    public class LoyaltyProgram
    {
        [Key]
        public int LoyaltyId { get; set; }

        [Required]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        public int TotalPoints { get; set; }

        public int PointsEarned { get; set; }

        public int PointsRedeemed { get; set; }

        public LoyaltyTier Tier { get; set; }

        public DateTime LastUpdated { get; set; }

        // Navigation Property
        public virtual User Customer { get; set; }
    }

    public enum LoyaltyTier
    {
        Bronze = 1,
        Silver = 2,
        Gold = 3,
        Platinum = 4
    }
}