using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PICKLEZONE.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public int LoyaltyPoints { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastLogin { get; set; }

        // Navigation Properties
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<CustomerNote> CustomerNotes { get; set; }

        // Comment this out for now
        // public virtual LoyaltyProgram LoyaltyProgram { get; set; }
    }

    public enum UserRole
    {
        Admin = 1,
        Staff = 2,
        Customer = 3,
        Organizer = 4,
    }
}