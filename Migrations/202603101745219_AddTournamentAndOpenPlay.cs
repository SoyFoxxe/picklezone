namespace PICKLEZONE.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTournamentAndOpenPlay : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.OpenPlayRegistrations",
                c => new
                    {
                        RegistrationId = c.Int(nullable: false, identity: true),
                        OpenPlayId = c.Int(nullable: false),
                        PlayerId = c.Int(nullable: false),
                        RegisteredAt = c.DateTime(nullable: false),
                        CheckedIn = c.Boolean(nullable: false),
                        CheckInTime = c.DateTime(),
                        PaymentId = c.Int(),
                    })
                .PrimaryKey(t => t.RegistrationId)
                .ForeignKey("dbo.OpenPlays", t => t.OpenPlayId)
                .ForeignKey("dbo.Payments", t => t.PaymentId)
                .ForeignKey("dbo.Users", t => t.PlayerId, cascadeDelete: true)
                .Index(t => t.OpenPlayId)
                .Index(t => t.PlayerId)
                .Index(t => t.PaymentId);
            
            CreateTable(
                "dbo.OpenPlays",
                c => new
                    {
                        OpenPlayId = c.Int(nullable: false, identity: true),
                        OrganizerId = c.Int(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        MaxPlayers = c.Int(nullable: false),
                        CurrentPlayers = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        Description = c.String(),
                        PricePerPlayer = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        Organizer_UserId = c.Int(),
                    })
                .PrimaryKey(t => t.OpenPlayId)
                .ForeignKey("dbo.Users", t => t.Organizer_UserId)
                .Index(t => t.Organizer_UserId);
            
            CreateTable(
                "dbo.TournamentMatches",
                c => new
                    {
                        MatchId = c.Int(nullable: false, identity: true),
                        TournamentId = c.Int(nullable: false),
                        Round = c.Int(nullable: false),
                        Team1Id = c.Int(),
                        Team2Id = c.Int(),
                        WinnerId = c.Int(),
                        CourtId = c.Int(),
                        ScheduledTime = c.DateTime(),
                        StartTime = c.DateTime(),
                        EndTime = c.DateTime(),
                        Score = c.String(maxLength: 500),
                        Status = c.Int(nullable: false),
                        NextMatchId = c.Int(),
                    })
                .PrimaryKey(t => t.MatchId)
                .ForeignKey("dbo.Courts", t => t.CourtId)
                .ForeignKey("dbo.TournamentMatches", t => t.NextMatchId)
                .ForeignKey("dbo.TournamentTeams", t => t.Team1Id)
                .ForeignKey("dbo.TournamentTeams", t => t.Team2Id)
                .ForeignKey("dbo.Tournaments", t => t.TournamentId)
                .ForeignKey("dbo.TournamentTeams", t => t.WinnerId)
                .Index(t => t.TournamentId)
                .Index(t => t.Team1Id)
                .Index(t => t.Team2Id)
                .Index(t => t.WinnerId)
                .Index(t => t.CourtId)
                .Index(t => t.NextMatchId);
            
            CreateTable(
                "dbo.TournamentTeams",
                c => new
                    {
                        TeamId = c.Int(nullable: false, identity: true),
                        TeamName = c.String(nullable: false, maxLength: 100),
                        TournamentId = c.Int(nullable: false),
                        CaptainId = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.CaptainId, cascadeDelete: true)
                .ForeignKey("dbo.Tournaments", t => t.TournamentId)
                .Index(t => t.TournamentId)
                .Index(t => t.CaptainId);
            
            CreateTable(
                "dbo.TournamentPlayers",
                c => new
                    {
                        TournamentPlayerId = c.Int(nullable: false, identity: true),
                        TeamId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        Role = c.Int(nullable: false),
                        JoinedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.TournamentPlayerId)
                .ForeignKey("dbo.TournamentTeams", t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.TeamId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.TournamentRegistrations",
                c => new
                    {
                        RegistrationId = c.Int(nullable: false, identity: true),
                        TournamentId = c.Int(nullable: false),
                        TeamId = c.Int(nullable: false),
                        RegistrationDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        AmountPaid = c.Decimal(precision: 18, scale: 2),
                        PaymentId = c.Int(),
                        Notes = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.RegistrationId)
                .ForeignKey("dbo.Payments", t => t.PaymentId)
                .ForeignKey("dbo.TournamentTeams", t => t.TeamId)
                .ForeignKey("dbo.Tournaments", t => t.TournamentId)
                .Index(t => t.TournamentId)
                .Index(t => t.TeamId)
                .Index(t => t.PaymentId);
            
            CreateTable(
                "dbo.Tournaments",
                c => new
                    {
                        TournamentId = c.Int(nullable: false, identity: true),
                        TournamentName = c.String(nullable: false, maxLength: 100),
                        OrganizerId = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 500),
                        MaxParticipants = c.Int(nullable: false),
                        CurrentParticipants = c.Int(nullable: false),
                        EntryFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MinTeamSize = c.Int(nullable: false),
                        MaxTeamSize = c.Int(nullable: false),
                        Format = c.Int(nullable: false),
                        Prizes = c.String(maxLength: 500),
                        Rules = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        Organizer_UserId = c.Int(),
                    })
                .PrimaryKey(t => t.TournamentId)
                .ForeignKey("dbo.Users", t => t.Organizer_UserId)
                .Index(t => t.Organizer_UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TournamentMatches", "WinnerId", "dbo.TournamentTeams");
            DropForeignKey("dbo.TournamentMatches", "TournamentId", "dbo.Tournaments");
            DropForeignKey("dbo.TournamentMatches", "Team2Id", "dbo.TournamentTeams");
            DropForeignKey("dbo.TournamentMatches", "Team1Id", "dbo.TournamentTeams");
            DropForeignKey("dbo.TournamentTeams", "TournamentId", "dbo.Tournaments");
            DropForeignKey("dbo.TournamentRegistrations", "TournamentId", "dbo.Tournaments");
            DropForeignKey("dbo.Tournaments", "Organizer_UserId", "dbo.Users");
            DropForeignKey("dbo.TournamentRegistrations", "TeamId", "dbo.TournamentTeams");
            DropForeignKey("dbo.TournamentRegistrations", "PaymentId", "dbo.Payments");
            DropForeignKey("dbo.TournamentPlayers", "UserId", "dbo.Users");
            DropForeignKey("dbo.TournamentPlayers", "TeamId", "dbo.TournamentTeams");
            DropForeignKey("dbo.TournamentTeams", "CaptainId", "dbo.Users");
            DropForeignKey("dbo.TournamentMatches", "NextMatchId", "dbo.TournamentMatches");
            DropForeignKey("dbo.TournamentMatches", "CourtId", "dbo.Courts");
            DropForeignKey("dbo.OpenPlayRegistrations", "PlayerId", "dbo.Users");
            DropForeignKey("dbo.OpenPlayRegistrations", "PaymentId", "dbo.Payments");
            DropForeignKey("dbo.OpenPlayRegistrations", "OpenPlayId", "dbo.OpenPlays");
            DropForeignKey("dbo.OpenPlays", "Organizer_UserId", "dbo.Users");
            DropIndex("dbo.Tournaments", new[] { "Organizer_UserId" });
            DropIndex("dbo.TournamentRegistrations", new[] { "PaymentId" });
            DropIndex("dbo.TournamentRegistrations", new[] { "TeamId" });
            DropIndex("dbo.TournamentRegistrations", new[] { "TournamentId" });
            DropIndex("dbo.TournamentPlayers", new[] { "UserId" });
            DropIndex("dbo.TournamentPlayers", new[] { "TeamId" });
            DropIndex("dbo.TournamentTeams", new[] { "CaptainId" });
            DropIndex("dbo.TournamentTeams", new[] { "TournamentId" });
            DropIndex("dbo.TournamentMatches", new[] { "NextMatchId" });
            DropIndex("dbo.TournamentMatches", new[] { "CourtId" });
            DropIndex("dbo.TournamentMatches", new[] { "WinnerId" });
            DropIndex("dbo.TournamentMatches", new[] { "Team2Id" });
            DropIndex("dbo.TournamentMatches", new[] { "Team1Id" });
            DropIndex("dbo.TournamentMatches", new[] { "TournamentId" });
            DropIndex("dbo.OpenPlays", new[] { "Organizer_UserId" });
            DropIndex("dbo.OpenPlayRegistrations", new[] { "PaymentId" });
            DropIndex("dbo.OpenPlayRegistrations", new[] { "PlayerId" });
            DropIndex("dbo.OpenPlayRegistrations", new[] { "OpenPlayId" });
            DropTable("dbo.Tournaments");
            DropTable("dbo.TournamentRegistrations");
            DropTable("dbo.TournamentPlayers");
            DropTable("dbo.TournamentTeams");
            DropTable("dbo.TournamentMatches");
            DropTable("dbo.OpenPlays");
            DropTable("dbo.OpenPlayRegistrations");
        }
    }
}
