using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class Tournament
    {
        [Key]
        public int TournamentId { get; set; }

        [Required]
        [StringLength(100)]
        public string TournamentName { get; set; } = string.Empty;

        [Required]
        public int OrganizerId { get; set; } // UserId of the organizer

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public TournamentStatus Status { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int MaxParticipants { get; set; }

        public int CurrentParticipants { get; set; }

        [Required]
        public decimal EntryFee { get; set; }

        [Required]
        public int MinTeamSize { get; set; }

        [Required]
        public int MaxTeamSize { get; set; }

        [Required]
        public TournamentFormat Format { get; set; } // Singles, Doubles, Teams

        [StringLength(500)]
        public string Prizes { get; set; } = string.Empty;

        [StringLength(500)]
        public string Rules { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual User Organizer { get; set; }
        public virtual ICollection<TournamentRegistration> Registrations { get; set; }
        public virtual ICollection<TournamentMatch> Matches { get; set; }
    }

    public enum TournamentStatus
    {
        Draft = 1,
        RegistrationOpen = 2,
        RegistrationClosed = 3,
        InProgress = 4,
        Completed = 5,
        Cancelled = 6
    }

    public enum TournamentFormat
    {
        Singles = 1,
        Doubles = 2,
        TeamDoubles = 3,
        RoundRobin = 4,
        Knockout = 5
    }
}