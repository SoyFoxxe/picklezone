using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class OpenPlay
    {
        [Key]
        public int OpenPlayId { get; set; }

        [Required]
        public int OrganizerId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public int MaxPlayers { get; set; }

        public int CurrentPlayers { get; set; }

        public OpenPlayStatus Status { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal PricePerPlayer { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual User Organizer { get; set; }
        public virtual ICollection<OpenPlayRegistration> Registrations { get; set; }
    }

    public enum OpenPlayStatus
    {
        Scheduled = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Full = 5
    }
}