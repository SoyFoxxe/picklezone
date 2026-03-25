using System;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class CheckIn
    {
        [Key]
        public int CheckInId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int StaffId { get; set; }

        public DateTime CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public int NumberOfPlayers { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Booking? Booking { get; set; }
        public virtual User? Customer { get; set; }
        public virtual User? Staff { get; set; }
    }
}