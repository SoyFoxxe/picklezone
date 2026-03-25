using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PICKLEZONE.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int CourtId { get; set; }

        [Required]
        public int TimeSlotId { get; set; }

        public int? StaffId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Required]
        public BookingStatus Status { get; set; }

        public int NumberOfPlayers { get; set; }

        [StringLength(500)]
        public string? SpecialRequests { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Check-in properties
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public int? CheckInStaffId { get; set; }
        [StringLength(500)]
        public string? CheckInNotes { get; set; }

        // Navigation Properties
        [ForeignKey("CustomerId")]
        public virtual User? Customer { get; set; }

        [ForeignKey("CourtId")]
        public virtual Court? Court { get; set; }

        [ForeignKey("TimeSlotId")]
        public virtual TimeSlot? TimeSlot { get; set; }

        [ForeignKey("StaffId")]
        public virtual User? Staff { get; set; }

        [ForeignKey("CheckInStaffId")]
        public virtual User? CheckInStaff { get; set; }

        // A booking can have multiple payments (if we allow partial payments)
        public virtual ICollection<Payment>? Payments { get; set; }

        // REMOVED: public virtual Payment? Payment { get; set; }
    }

    public enum BookingStatus
    {
        Pending = 1,
        Confirmed = 2,
        CheckedIn = 3,
        Completed = 4,
        Cancelled = 5,
        NoShow = 6
    }
}