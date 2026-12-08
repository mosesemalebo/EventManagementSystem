using EventManagementSystem.Models;
using EventManagementSystem.Services;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EventManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        // GET: Home/UserDashboard
        [Authorize(Roles = "StandardUser")]
        public ActionResult UserDashboard()
        {
            var userId = User.Identity.GetUserId();

            using (var db = new ApplicationDbContext())
            {
                var userBookings = db.Bookings
                    .Where(b => b.ApplicationUserId == userId);

                ViewBag.TotalBookings = userBookings.Count();

                ViewBag.ConfirmedBookings = userBookings.Count(b =>
                    b.Status == "Confirmed");

                ViewBag.PendingBookings = userBookings.Count(b =>
                    b.Status == "Pending");

                ViewBag.UpcomingEvents = userBookings.Count(b =>
                    b.Status == "Confirmed" &&
                    b.Event.EventDate >= DateTime.Now);

                ViewBag.RecentBookings = userBookings
                    .Include(b => b.Event)
                    .Include(b => b.Attendee)
                    .OrderByDescending(b => b.BookingDate)
                    .Take(5)
                    .ToList();

                ViewBag.UpcomingBookings = userBookings
                    .Include(b => b.Event)
                    .Where(b =>
                        b.Status == "Confirmed" &&
                        b.Event.EventDate >= DateTime.Now)
                    .OrderBy(b => b.Event.EventDate)
                    .ToList();
            }

            return View();
        }


        [Authorize(Roles = "Admin")]
        public ActionResult Dashboard(DateTime? startDate, DateTime? endDate, int? eventId)
        {
            using (var db = new ApplicationDbContext())
            {
                // Default reporting period: last six calendar months
                DateTime start = startDate ?? new DateTime(
                    DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-5);

                DateTime end = endDate ?? DateTime.Now.Date;

                // Keep the date range valid
                if (start.Date > end.Date)
                {
                    start = end.Date;
                }

                // Overall system statistics
                ViewBag.TotalEvents = db.Events.Count();
                ViewBag.TotalBookings = db.Bookings.Count();
                ViewBag.TotalAttendees = db.Attendees.Count();
                ViewBag.UpcomingEvents = db.Events.Count(
                    e => e.EventDate >= DateTime.Now);

                ViewBag.NextEvents = db.Events
                    .Where(e => e.EventDate >= DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(5)
                    .ToList();

                // Event filter dropdown
                ViewBag.Events = new SelectList(
                    db.Events.OrderBy(e => e.Title).ToList(),
                    "EventId",
                    "Title",
                    eventId
                );

                // Selected filter values
                ViewBag.StartDate = start.ToString("yyyy-MM-dd");
                ViewBag.EndDate = end.ToString("yyyy-MM-dd");
                ViewBag.SelectedEventId = eventId;

                
                // Calculate the date boundary outside the LINQ query
                DateTime startDateBoundary = start.Date;
                DateTime endDateBoundary = end.Date.AddDays(1);

                // Filter bookings by date
                var bookingsQuery = db.Bookings.Where(b =>
                    b.BookingDate >= startDateBoundary &&
                    b.BookingDate < endDateBoundary);

                // Apply event filter when selected
                if (eventId.HasValue)
                {
                    bookingsQuery = bookingsQuery.Where(
                        b => b.EventId == eventId.Value);
                }

                var filteredBookings = bookingsQuery.ToList();

                // Filtered booking statistics
                ViewBag.PendingBookings =
                    filteredBookings.Count(b => b.Status == "Pending");

                ViewBag.ConfirmedBookings =
                    filteredBookings.Count(b => b.Status == "Confirmed");

                ViewBag.RejectedBookings =
                    filteredBookings.Count(b => b.Status == "Rejected");

                ViewBag.CancelledBookings =
                    filteredBookings.Count(b => b.Status == "Cancelled");

                // Booking confirmation rate
                int totalFilteredBookings = filteredBookings.Count;

                int confirmedBookings = filteredBookings.Count(
                    b => b.Status == "Confirmed");

                ViewBag.ConfirmationRate = totalFilteredBookings > 0
                    ? Math.Round(
                        (double)confirmedBookings / totalFilteredBookings * 100, 1)
                    : 0;

                // Monthly booking trends
                var firstMonth = new DateTime(start.Year, start.Month, 1);
                var lastMonth = new DateTime(end.Year, end.Month, 1);

                int monthCount =
                    ((lastMonth.Year - firstMonth.Year) * 12)
                    + lastMonth.Month - firstMonth.Month + 1;

                var monthlyLabels = Enumerable.Range(0, monthCount)
                    .Select(i => firstMonth.AddMonths(i).ToString("MMM yyyy"))
                    .ToList();

                var monthlyValues = Enumerable.Range(0, monthCount)
                    .Select(i =>
                    {
                        var month = firstMonth.AddMonths(i);

                        return filteredBookings.Count(b =>
                            b.BookingDate.Year == month.Year &&
                            b.BookingDate.Month == month.Month);
                    })
                    .ToList();

                ViewBag.MonthlyBookingLabels = monthlyLabels;
                ViewBag.MonthlyBookingValues = monthlyValues;

                // Most popular events within selected filters
                var popularEvents = filteredBookings
                    .GroupBy(b => b.EventId)
                    .Select(g => new
                    {
                        EventId = g.Key,
                        Total = g.Count()
                    })
                    .OrderByDescending(g => g.Total)
                    .Take(5)
                    .ToList();

                var popularEventIds = popularEvents
                    .Select(e => e.EventId)
                    .ToList();

                var popularEventNames = db.Events
                    .Where(e => popularEventIds.Contains(e.EventId))
                    .ToList()
                    .ToDictionary(e => e.EventId, e => e.Title);

                ViewBag.PopularEventLabels = popularEvents
                    .Select(e => popularEventNames.ContainsKey(e.EventId)
                        ? popularEventNames[e.EventId]
                        : "Unknown Event")
                    .ToList();

                ViewBag.PopularEventValues = popularEvents
                    .Select(e => e.Total)
                    .ToList();
            }

            return View();
        }




        public ActionResult About()
        {
            ViewBag.Title = "About Us";
            ViewBag.Message = "Simplifying event planning and management.";

            return View();
        }


        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (var db = new ApplicationDbContext())
            {
                var contactMessage = new ContactMessage
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Subject = model.Subject,
                    Message = model.Message,
                    SubmittedAt = DateTime.Now,
                    Status = "Unread"
                };

                db.ContactMessages.Add(contactMessage);
                db.SaveChanges();
            }

            try
            {
                string adminEmail = ConfigurationManager.AppSettings["FromEmail"];

                string subject = "New Contact Message - Event Management System";

                string body = $@"
            <h2>New Contact Message</h2>

            <p>A visitor has submitted a new message through your website.</p>

            <p><strong>Name:</strong> {System.Web.HttpUtility.HtmlEncode(model.FullName)}</p>

            <p><strong>Email:</strong> {System.Web.HttpUtility.HtmlEncode(model.Email)}</p>

            <p><strong>Subject:</strong> {System.Web.HttpUtility.HtmlEncode(model.Subject)}</p>

            <p><strong>Message:</strong></p>

            <p>{System.Web.HttpUtility.HtmlEncode(model.Message).Replace("\n", "<br/>")}</p>

            <hr/>

            <p>Please log in to the Event Management System Admin Dashboard
            to manage this message.</p>
        ";

                var emailService = new EmailService();

                emailService.SendEmail(adminEmail, subject, body);
            }
            catch (Exception)
            {
                TempData["ContactEmailWarning"] =
                    "Your message was received, but the email notification could not be sent.";
            }

            TempData["ContactSuccess"] =
                "Thank you for contacting us! Your message has been received.";

            return RedirectToAction("Contact");
        }


    }
}