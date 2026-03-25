using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public enum RegistrationStatus
{
    Pending = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Withdrawn = 4,
    Disqualified = 5
}

namespace PICKLEZONE.Models
{
    public class TournamentRegistration
    {
        [Key]
        public int RegistrationId { get; set; }

        [Required]
        public int TournamentId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; }

        [Required]
        public RegistrationStatus Status { get; set; }

        public decimal? AmountPaid { get; set; }

        public int? PaymentId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties with ForeignKey attributes
        [ForeignKey("TournamentId")]
        public virtual Tournament Tournament { get; set; }

        [ForeignKey("TeamId")]
        public virtual TournamentTeam Team { get; set; }

        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; }
    }
}