using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class LoyaltyTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public int LoyaltyId { get; set; }

        public int? BookingId { get; set; }

        public int Points { get; set; }

        public TransactionType Type { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime TransactionDate { get; set; }

        // Navigation Properties
        public virtual LoyaltyProgram LoyaltyProgram { get; set; }
        public virtual Booking Booking { get; set; }
    }

    public enum TransactionType
    {
        Earned = 1,
        Redeemed = 2,
        Bonus = 3,
        Expired = 4,
        Adjusted = 5
    }
}