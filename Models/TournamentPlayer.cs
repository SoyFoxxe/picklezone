using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public enum PlayerRole
{
    Captain = 1,
    Player = 2,
    Substitute = 3
}

namespace PICKLEZONE.Models
{
    public class TournamentPlayer
    {
        [Key]
        public int TournamentPlayerId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public PlayerRole Role { get; set; }

        public DateTime JoinedAt { get; set; }

        // Navigation properties with ForeignKey attributes
        [ForeignKey("TeamId")]
        public virtual TournamentTeam Team { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}