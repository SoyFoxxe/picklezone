using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public enum MatchStatus
{
    Scheduled = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4,
    Walkover = 5
}

namespace PICKLEZONE.Models
{
    public class TournamentMatch
    {
        [Key]
        public int MatchId { get; set; }

        [Required]
        public int TournamentId { get; set; }

        [Required]
        public int Round { get; set; }

        public int? Team1Id { get; set; }
        public int? Team2Id { get; set; }
        public int? WinnerId { get; set; }
        public int? CourtId { get; set; }

        public DateTime? ScheduledTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [StringLength(500)]
        public string? Score { get; set; }

        public MatchStatus Status { get; set; }

        public int? NextMatchId { get; set; }

        // Navigation properties with ForeignKey attributes
        [ForeignKey("TournamentId")]
        public virtual Tournament Tournament { get; set; }

        [ForeignKey("Team1Id")]
        public virtual TournamentTeam Team1 { get; set; }

        [ForeignKey("Team2Id")]
        public virtual TournamentTeam Team2 { get; set; }

        [ForeignKey("WinnerId")]
        public virtual TournamentTeam Winner { get; set; }

        [ForeignKey("CourtId")]
        public virtual Court Court { get; set; }

        [ForeignKey("NextMatchId")]
        public virtual TournamentMatch NextMatch { get; set; }
    }
}