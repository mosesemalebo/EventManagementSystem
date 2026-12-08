
using System;
using System.Collections.Generic;
using EventManagementSystem.Models;

namespace EventManagementSystem.ViewModels
{
    public class BookingReportViewModel
    {
        public List<Booking> Bookings { get; set; }

        public string SelectedStatus { get; set; }

        public int? SelectedEventId { get; set; }

        public List<System.Web.Mvc.SelectListItem> Events { get; set; }

        public int TotalBookings { get; set; }

        public int PendingBookings { get; set; }

        public int ConfirmedBookings { get; set; }

        public int RejectedBookings { get; set; }

        public int CancelledBookings { get; set; }
    }
}
