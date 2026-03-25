using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class CustomerNote
    {
        [Key]
        public int NoteId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; }

        public NoteType Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsImportant { get; set; }

        // Navigation Properties
        public virtual User Customer { get; set; }
        public virtual User Staff { get; set; }
    }

    public enum NoteType
    {
        General = 1,
        Complaint = 2,
        Preference = 3,
        SpecialRequest = 4,
        Reminder = 5
    }
}