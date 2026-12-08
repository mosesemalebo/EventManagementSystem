
using System;
using System.ComponentModel.DataAnnotations;

namespace EventManagementSystem.Models
{
    public class ContactMessage
    {
        public int ContactMessageId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; }

        [Required]
        [StringLength(150)]
        public string Subject { get; set; }

        [Required]
        [StringLength(2000)]
        public string Message { get; set; }

        public DateTime SubmittedAt { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }
    }
}
