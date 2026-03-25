using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PICKLEZONE.Models
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("Booking")]  // This tells EF that BookingId is the foreign key
        public int BookingId { get; set; }

        [Required]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [ForeignKey("Staff")]
        public int? StaffId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public int? LoyaltyPointsUsed { get; set; }

        [Required]
        public decimal FinalAmount { get; set; }

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        public PaymentStatus Status { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation Properties
        public virtual Booking Booking { get; set; }
        public virtual User Customer { get; set; }
        public virtual User Staff { get; set; }
    }

    public enum PaymentMethod
    {
        Cash = 1,
        GCash = 2,
        Maya = 3,
        CreditCard = 4,
        BankTransfer = 5
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Paid = 2,
        Partial = 3,
        Refunded = 4,
        Failed = 5
    }
}