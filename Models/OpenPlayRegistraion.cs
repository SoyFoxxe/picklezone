using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PICKLEZONE.Models
{
    public class OpenPlayRegistration
    {
        [Key]
        public int RegistrationId { get; set; }

        [Required]
        public int OpenPlayId { get; set; }

        [Required]
        public int PlayerId { get; set; }

        public DateTime RegisteredAt { get; set; }

        public bool CheckedIn { get; set; }

        public DateTime? CheckInTime { get; set; }

        public int? PaymentId { get; set; }

        // Navigation properties with ForeignKey attributes
        [ForeignKey("OpenPlayId")]
        public virtual OpenPlay OpenPlay { get; set; }

        [ForeignKey("PlayerId")]
        public virtual User Player { get; set; }

        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; }
    }
}