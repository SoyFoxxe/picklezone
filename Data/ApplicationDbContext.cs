using System.Data.Entity;
using PICKLEZONE.Models;

namespace PICKLEZONE.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("name=DefaultConnection")
        {
            Database.SetInitializer<ApplicationDbContext>(null); // Disables model check
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Court> Courts { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CustomerNote> CustomerNotes { get; set; }
        public DbSet<LoyaltyProgram> LoyaltyPrograms { get; set; }
        public DbSet<CheckIn> CheckIns { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<TournamentRegistration> TournamentRegistrations { get; set; }
        public DbSet<TournamentTeam> TournamentTeams { get; set; }
        public DbSet<TournamentPlayer> TournamentPlayers { get; set; }
        public DbSet<TournamentMatch> TournamentMatches { get; set; }
        public DbSet<OpenPlay> OpenPlays { get; set; }
        public DbSet<OpenPlayRegistration> OpenPlayRegistrations { get; set; }

       

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // USER - BOOKING relationship (One-to-Many)
            modelBuilder.Entity<Booking>()
                .HasRequired(b => b.Customer)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .WillCascadeOnDelete(false);

            // USER - PAYMENT relationship (One-to-Many)
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Customer)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.CustomerId)
                .WillCascadeOnDelete(false);

            // USER - CUSTOMERNOTE relationship (One-to-Many)
            modelBuilder.Entity<CustomerNote>()
                .HasRequired(n => n.Customer)
                .WithMany(u => u.CustomerNotes)
                .HasForeignKey(n => n.CustomerId)
                .WillCascadeOnDelete(false);

            // STAFF - CUSTOMERNOTE relationship (One-to-Many)
            modelBuilder.Entity<CustomerNote>()
                .HasRequired(n => n.Staff)
                .WithMany()
                .HasForeignKey(n => n.StaffId)
                .WillCascadeOnDelete(false);

            // BOOKING - COURT relationship
            modelBuilder.Entity<Booking>()
                .HasRequired(b => b.Court)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CourtId)
                .WillCascadeOnDelete(false);

            // BOOKING - TIMESLOT relationship
            modelBuilder.Entity<Booking>()
                .HasRequired(b => b.TimeSlot)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TimeSlotId)
                .WillCascadeOnDelete(false);

            // BOOKING - STAFF relationship (who created the booking)
            modelBuilder.Entity<Booking>()
                .HasOptional(b => b.Staff)
                .WithMany()
                .HasForeignKey(b => b.StaffId)
                .WillCascadeOnDelete(false);

            // BOOKING - CHECKIN STAFF relationship
            modelBuilder.Entity<Booking>()
                .HasOptional(b => b.CheckInStaff)
                .WithMany()
                .HasForeignKey(b => b.CheckInStaffId)
                .WillCascadeOnDelete(false);

            // PAYMENT - BOOKING relationship (One-to-Many) - FIXED
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Booking)
                .WithMany(b => b.Payments)  // A booking can have multiple payments
                .HasForeignKey(p => p.BookingId)
                .WillCascadeOnDelete(true);

            // PAYMENT - STAFF relationship
            modelBuilder.Entity<Payment>()
                .HasOptional(p => p.Staff)
                .WithMany()
                .HasForeignKey(p => p.StaffId)
                .WillCascadeOnDelete(false);

            // LOYALTYPROGRAM - USER relationship (One-to-One)
            modelBuilder.Entity<LoyaltyProgram>()
                .HasRequired(l => l.Customer)
                .WithMany()
                .HasForeignKey(l => l.CustomerId)
                .WillCascadeOnDelete(false);

            // COURTS - TIMESLOTS relationship
            modelBuilder.Entity<TimeSlot>()
                .HasRequired(t => t.Court)
                .WithMany(c => c.TimeSlots)
                .HasForeignKey(t => t.CourtId)
                .WillCascadeOnDelete(false);

            // TOURNAMENT RELATIONSHIPS
            modelBuilder.Entity<TournamentRegistration>()
                .HasRequired(r => r.Tournament)
                .WithMany(t => t.Registrations)
                .HasForeignKey(r => r.TournamentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TournamentRegistration>()
                .HasRequired(r => r.Team)
                .WithMany(t => t.Registrations)
                .HasForeignKey(r => r.TeamId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TournamentMatch>()
                .HasRequired(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TournamentTeam>()
                .HasRequired(t => t.Tournament)
                .WithMany()
                .HasForeignKey(t => t.TournamentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TournamentPlayer>()
                .HasRequired(p => p.Team)
                .WithMany(t => t.Players)
                .HasForeignKey(p => p.TeamId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OpenPlayRegistration>()
                .HasRequired(r => r.OpenPlay)
                .WithMany(o => o.Registrations)
                .HasForeignKey(r => r.OpenPlayId)
                .WillCascadeOnDelete(false);
        }
    }
}