
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagementSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [Required]
        public int EventId { get; set; }

        [Required]
        public int AttendeeId { get; set; }

        [Required]
        public string ApplicationUserId { get; set; }

        public DateTime BookingDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        // Relationship with Event
        [ForeignKey("EventId")]
        public virtual Event Event { get; set; }

        // Relationship with Attendee
        [ForeignKey("AttendeeId")]
        public virtual Attendee Attendee { get; set; }

        // Relationship with the user who created the booking
        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser ApplicationUser { get; set; }
    }
}
