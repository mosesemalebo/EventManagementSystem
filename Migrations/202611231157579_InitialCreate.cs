namespace EventManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Attendees",
                c => new
                    {
                        AttendeeId = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        Email = c.String(nullable: false, maxLength: 100),
                        Phone = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.AttendeeId);
            
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        BookingId = c.Int(nullable: false, identity: true),
                        EventId = c.Int(nullable: false),
                        AttendeeId = c.Int(nullable: false),
                        BookingDate = c.DateTime(nullable: false),
                        Status = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.BookingId)
                .ForeignKey("dbo.Attendees", t => t.AttendeeId, cascadeDelete: true)
                .ForeignKey("dbo.Events", t => t.EventId, cascadeDelete: true)
                .Index(t => t.EventId)
                .Index(t => t.AttendeeId);
            
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        EventId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 1000),
                        Venue = c.String(nullable: false, maxLength: 200),
                        EventDate = c.DateTime(nullable: false),
                        Capacity = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EventId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bookings", "EventId", "dbo.Events");
            DropForeignKey("dbo.Bookings", "AttendeeId", "dbo.Attendees");
            DropIndex("dbo.Bookings", new[] { "AttendeeId" });
            DropIndex("dbo.Bookings", new[] { "EventId" });
            DropTable("dbo.Events");
            DropTable("dbo.Bookings");
            DropTable("dbo.Attendees");
        }
    }
}
