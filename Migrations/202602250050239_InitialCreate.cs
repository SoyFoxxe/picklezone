namespace PICKLEZONE.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        BookingId = c.Int(nullable: false, identity: true),
                        CustomerId = c.Int(nullable: false),
                        CourtId = c.Int(nullable: false),
                        TimeSlotId = c.Int(nullable: false),
                        StaffId = c.Int(),
                        BookingDate = c.DateTime(nullable: false),
                        ScheduledDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        NumberOfPlayers = c.Int(nullable: false),
                        SpecialRequests = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        CheckInTime = c.DateTime(),
                        CheckOutTime = c.DateTime(),
                        CheckInStaffId = c.Int(),
                        CheckInNotes = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.BookingId)
                .ForeignKey("dbo.Users", t => t.CheckInStaffId)
                .ForeignKey("dbo.Courts", t => t.CourtId)
                .ForeignKey("dbo.Users", t => t.CustomerId)
                .ForeignKey("dbo.Users", t => t.StaffId)
                .ForeignKey("dbo.TimeSlots", t => t.TimeSlotId)
                .Index(t => t.CustomerId)
                .Index(t => t.CourtId)
                .Index(t => t.TimeSlotId)
                .Index(t => t.StaffId)
                .Index(t => t.CheckInStaffId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false),
                        PhoneNumber = c.String(nullable: false),
                        PasswordHash = c.String(),
                        Role = c.Int(nullable: false),
                        LoyaltyPoints = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        LastLogin = c.DateTime(),
                    })
                .PrimaryKey(t => t.UserId);
            
            CreateTable(
                "dbo.CustomerNotes",
                c => new
                    {
                        NoteId = c.Int(nullable: false, identity: true),
                        CustomerId = c.Int(nullable: false),
                        StaffId = c.Int(nullable: false),
                        Content = c.String(nullable: false, maxLength: 1000),
                        Type = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        IsImportant = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.NoteId)
                .ForeignKey("dbo.Users", t => t.CustomerId)
                .ForeignKey("dbo.Users", t => t.StaffId)
                .Index(t => t.CustomerId)
                .Index(t => t.StaffId);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        PaymentId = c.Int(nullable: false),
                        BookingId = c.Int(nullable: false),
                        CustomerId = c.Int(nullable: false),
                        StaffId = c.Int(),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountAmount = c.Decimal(precision: 18, scale: 2),
                        LoyaltyPointsUsed = c.Int(),
                        FinalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        PaymentDate = c.DateTime(nullable: false),
                        Notes = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.PaymentId)
                .ForeignKey("dbo.Users", t => t.CustomerId)
                .ForeignKey("dbo.Users", t => t.StaffId)
                .ForeignKey("dbo.Bookings", t => t.PaymentId, cascadeDelete: true)
                .Index(t => t.PaymentId)
                .Index(t => t.CustomerId)
                .Index(t => t.StaffId);
            
            CreateTable(
                "dbo.Courts",
                c => new
                    {
                        CourtId = c.Int(nullable: false, identity: true),
                        CourtNumber = c.String(nullable: false, maxLength: 50),
                        Description = c.String(maxLength: 200),
                        Status = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.CourtId);
            
            CreateTable(
                "dbo.TimeSlots",
                c => new
                    {
                        TimeSlotId = c.Int(nullable: false, identity: true),
                        CourtId = c.Int(nullable: false),
                        StartTime = c.Time(nullable: false, precision: 7),
                        EndTime = c.Time(nullable: false, precision: 7),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsPeakHour = c.Boolean(nullable: false),
                        AvailableDay = c.Int(),
                    })
                .PrimaryKey(t => t.TimeSlotId)
                .ForeignKey("dbo.Courts", t => t.CourtId)
                .Index(t => t.CourtId);
            
            CreateTable(
                "dbo.CheckIns",
                c => new
                    {
                        CheckInId = c.Int(nullable: false, identity: true),
                        BookingId = c.Int(nullable: false),
                        CustomerId = c.Int(nullable: false),
                        StaffId = c.Int(nullable: false),
                        CheckInTime = c.DateTime(nullable: false),
                        CheckOutTime = c.DateTime(),
                        NumberOfPlayers = c.Int(nullable: false),
                        Notes = c.String(maxLength: 500),
                        Customer_UserId = c.Int(),
                        Staff_UserId = c.Int(),
                    })
                .PrimaryKey(t => t.CheckInId)
                .ForeignKey("dbo.Bookings", t => t.BookingId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.Customer_UserId)
                .ForeignKey("dbo.Users", t => t.Staff_UserId)
                .Index(t => t.BookingId)
                .Index(t => t.Customer_UserId)
                .Index(t => t.Staff_UserId);
            
            CreateTable(
                "dbo.LoyaltyPrograms",
                c => new
                    {
                        LoyaltyId = c.Int(nullable: false, identity: true),
                        CustomerId = c.Int(nullable: false),
                        TotalPoints = c.Int(nullable: false),
                        PointsEarned = c.Int(nullable: false),
                        PointsRedeemed = c.Int(nullable: false),
                        Tier = c.Int(nullable: false),
                        LastUpdated = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LoyaltyId)
                .ForeignKey("dbo.Users", t => t.CustomerId)
                .Index(t => t.CustomerId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LoyaltyPrograms", "CustomerId", "dbo.Users");
            DropForeignKey("dbo.CheckIns", "Staff_UserId", "dbo.Users");
            DropForeignKey("dbo.CheckIns", "Customer_UserId", "dbo.Users");
            DropForeignKey("dbo.CheckIns", "BookingId", "dbo.Bookings");
            DropForeignKey("dbo.Bookings", "TimeSlotId", "dbo.TimeSlots");
            DropForeignKey("dbo.Bookings", "StaffId", "dbo.Users");
            DropForeignKey("dbo.Payments", "PaymentId", "dbo.Bookings");
            DropForeignKey("dbo.Bookings", "CustomerId", "dbo.Users");
            DropForeignKey("dbo.Bookings", "CourtId", "dbo.Courts");
            DropForeignKey("dbo.TimeSlots", "CourtId", "dbo.Courts");
            DropForeignKey("dbo.Bookings", "CheckInStaffId", "dbo.Users");
            DropForeignKey("dbo.Payments", "StaffId", "dbo.Users");
            DropForeignKey("dbo.Payments", "CustomerId", "dbo.Users");
            DropForeignKey("dbo.CustomerNotes", "StaffId", "dbo.Users");
            DropForeignKey("dbo.CustomerNotes", "CustomerId", "dbo.Users");
            DropIndex("dbo.LoyaltyPrograms", new[] { "CustomerId" });
            DropIndex("dbo.CheckIns", new[] { "Staff_UserId" });
            DropIndex("dbo.CheckIns", new[] { "Customer_UserId" });
            DropIndex("dbo.CheckIns", new[] { "BookingId" });
            DropIndex("dbo.TimeSlots", new[] { "CourtId" });
            DropIndex("dbo.Payments", new[] { "StaffId" });
            DropIndex("dbo.Payments", new[] { "CustomerId" });
            DropIndex("dbo.Payments", new[] { "PaymentId" });
            DropIndex("dbo.CustomerNotes", new[] { "StaffId" });
            DropIndex("dbo.CustomerNotes", new[] { "CustomerId" });
            DropIndex("dbo.Bookings", new[] { "CheckInStaffId" });
            DropIndex("dbo.Bookings", new[] { "StaffId" });
            DropIndex("dbo.Bookings", new[] { "TimeSlotId" });
            DropIndex("dbo.Bookings", new[] { "CourtId" });
            DropIndex("dbo.Bookings", new[] { "CustomerId" });
            DropTable("dbo.LoyaltyPrograms");
            DropTable("dbo.CheckIns");
            DropTable("dbo.TimeSlots");
            DropTable("dbo.Courts");
            DropTable("dbo.Payments");
            DropTable("dbo.CustomerNotes");
            DropTable("dbo.Users");
            DropTable("dbo.Bookings");
        }
    }
}
