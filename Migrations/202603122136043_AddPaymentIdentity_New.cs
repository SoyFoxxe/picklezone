namespace PICKLEZONE.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPaymentIdentity_New : DbMigration
    {
        public override void Up()
        {
            // First, drop foreign key constraints that reference Payments
            DropForeignKey("dbo.OpenPlayRegistrations", "PaymentId", "dbo.Payments");
            DropForeignKey("dbo.TournamentRegistrations", "PaymentId", "dbo.Payments");

            // Drop indexes on those foreign keys
            DropIndex("dbo.OpenPlayRegistrations", new[] { "PaymentId" });
            DropIndex("dbo.TournamentRegistrations", new[] { "PaymentId" });

            // Now recreate the Payments table with identity
            Sql(@"
        -- Create new table with identity
        CREATE TABLE dbo.Payments_new (
            PaymentId INT IDENTITY(1,1) NOT NULL,
            BookingId INT NOT NULL,
            CustomerId INT NOT NULL,
            StaffId INT NULL,
            Amount DECIMAL(18,2) NOT NULL,
            DiscountAmount DECIMAL(18,2) NULL,
            LoyaltyPointsUsed INT NULL,
            FinalAmount DECIMAL(18,2) NOT NULL,
            PaymentMethod INT NOT NULL,
            Status INT NOT NULL,
            PaymentDate DATETIME NOT NULL,
            Notes NVARCHAR(500) NULL
        );
        
        -- Copy data from old table
        INSERT INTO dbo.Payments_new (BookingId, CustomerId, StaffId, Amount, DiscountAmount,
            LoyaltyPointsUsed, FinalAmount, PaymentMethod, Status, PaymentDate, Notes)
        SELECT BookingId, CustomerId, StaffId, Amount, DiscountAmount,
            LoyaltyPointsUsed, FinalAmount, PaymentMethod, Status, PaymentDate, Notes
        FROM dbo.Payments;
        
        -- Drop old table
        DROP TABLE dbo.Payments;
        
        -- Rename new table
        EXEC sp_rename 'dbo.Payments_new', 'Payments';
        
        -- Add primary key constraint
        ALTER TABLE dbo.Payments ADD CONSTRAINT PK_Payments PRIMARY KEY (PaymentId);
    ");

            // Recreate indexes on Payments table
            CreateIndex("dbo.Payments", "BookingId");
            CreateIndex("dbo.Payments", "CustomerId");
            CreateIndex("dbo.Payments", "StaffId");

            // Recreate foreign key constraints
            AddForeignKey("dbo.OpenPlayRegistrations", "PaymentId", "dbo.Payments", "PaymentId");
            AddForeignKey("dbo.TournamentRegistrations", "PaymentId", "dbo.Payments", "PaymentId");

            // Recreate indexes on referencing tables
            CreateIndex("dbo.OpenPlayRegistrations", "PaymentId");
            CreateIndex("dbo.TournamentRegistrations", "PaymentId");
        }

        public override void Down()
        {
            // This migration cannot be rolled back
        }
    }
}
