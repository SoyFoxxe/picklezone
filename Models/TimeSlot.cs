using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class TimeSlot
    {
        [Key]
        public int TimeSlotId { get; set; }

        [Required]
        public int CourtId { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        public decimal Price { get; set; }

        public bool IsPeakHour { get; set; }

        public DayOfWeek? AvailableDay { get; set; }

        // Navigation Properties
        public virtual Court Court { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}