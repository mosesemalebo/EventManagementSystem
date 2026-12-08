
using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace EventManagementSystem.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("EventManagementConnection")
        {
        }

        public DbSet<Event> Events { get; set; }

        public DbSet<Attendee> Attendees { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<ContactMessage> ContactMessages { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}
