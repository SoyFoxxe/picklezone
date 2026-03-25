using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PICKLEZONE.Models
{
    public class TournamentTeam
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [Required]
        public int TournamentId { get; set; }

        [Required]
        public int CaptainId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties with ForeignKey attributes
        [ForeignKey("TournamentId")]
        public virtual Tournament Tournament { get; set; }

        [ForeignKey("CaptainId")]
        public virtual User Captain { get; set; }

        public virtual ICollection<TournamentPlayer> Players { get; set; }
        public virtual ICollection<TournamentRegistration> Registrations { get; set; }
    }
}