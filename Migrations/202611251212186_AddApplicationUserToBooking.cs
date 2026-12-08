
namespace EventManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddApplicationUserToBooking : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bookings", "ApplicationUserId",
                c => c.String(maxLength: 128));

            Sql(@"UPDATE dbo.Bookings
                  SET ApplicationUserId = '5b143806-046d-4f3a-8782-6916b5d503da'
                  WHERE ApplicationUserId IS NULL");

            AlterColumn("dbo.Bookings", "ApplicationUserId",
                c => c.String(nullable: false, maxLength: 128));

            CreateIndex("dbo.Bookings", "ApplicationUserId");

            AddForeignKey("dbo.Bookings", "ApplicationUserId",
                "dbo.AspNetUsers", "Id", cascadeDelete: true);
        }

        public override void Down()
        {
            DropForeignKey("dbo.Bookings",
                "ApplicationUserId", "dbo.AspNetUsers");

            DropIndex("dbo.Bookings", new[] { "ApplicationUserId" });

            DropColumn("dbo.Bookings", "ApplicationUserId");
        }
    }
}
