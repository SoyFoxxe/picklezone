using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class Court
    {
        [Key]
        public int CourtId { get; set; }

        [Required]
        [StringLength(50)]
        public string CourtNumber { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        public CourtStatus Status { get; set; }

        public bool IsActive { get; set; }

        // Navigation Properties
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<TimeSlot> TimeSlots { get; set; }
    }

    public enum CourtStatus
    {
        Available = 1,
        Occupied = 2,
        UnderMaintenance = 3,
        Reserved = 4
    }
}