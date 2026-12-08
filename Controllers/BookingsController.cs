
using System;
using System.Linq;
using System.Data.Entity;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using EventManagementSystem.Models;
using EventManagementSystem.Services;
using EventManagementSystem.ViewModels;
using ClosedXML.Excel;
using System.IO;

namespace EventManagementSystem.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Populate dropdown lists
        private void PopulateDropdowns()
        {
            ViewBag.EventId = new SelectList(
                db.Events.ToList(),
                "EventId",
                "Title"
            );

            var attendees = db.Attendees
                .Select(a => new
                {
                    a.AttendeeId,
                    DisplayName = a.FirstName + " " + a.LastName
                })
                .ToList();

            ViewBag.AttendeeId = new SelectList(
                attendees,
                "AttendeeId",
                "DisplayName"
            );
        }

        // GET: Bookings
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();

            var bookings = db.Bookings
                .Where(b => b.ApplicationUserId == userId)
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .ToList();

            return View(bookings);
        }


        // GET: Bookings/Manage
        [Authorize(Roles = "Admin")]
        public ActionResult Manage(string searchTerm, string status, int? eventId)
        {
            var bookingsQuery = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .AsQueryable();

            // Search by attendee name, email or event name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                bookingsQuery = bookingsQuery.Where(b =>
                    b.Attendee.FirstName.Contains(searchTerm) ||
                    b.Attendee.LastName.Contains(searchTerm) ||
                    b.Attendee.Email.Contains(searchTerm) ||
                    b.Event.Title.Contains(searchTerm));
            }

            // Filter by booking status
            if (!string.IsNullOrWhiteSpace(status))
            {
                bookingsQuery = bookingsQuery.Where(b =>
                    b.Status == status);
            }

            // Filter by event
            if (eventId.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b =>
                    b.EventId == eventId.Value);
            }

            var bookings = bookingsQuery
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            // Event dropdown
            ViewBag.Events = new SelectList(
                db.Events.OrderBy(e => e.Title).ToList(),
                "EventId",
                "Title",
                eventId
            );

            // Preserve selected filter values
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedEventId = eventId;

            return View(bookings);
        }



        // GET: Bookings/Reports
        [Authorize(Roles = "Admin")]
        public ActionResult Reports(string status, int? eventId, int page = 1)
        {
            const int pageSize = 10;

            var bookingsQuery = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .AsQueryable();

            // Filter by booking status
            if (!string.IsNullOrEmpty(status))
            {
                bookingsQuery = bookingsQuery.Where(b => b.Status == status);
            }

            // Filter by event
            if (eventId.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(
                    b => b.EventId == eventId.Value);
            }

            // Count filtered bookings before pagination
            int totalRecords = bookingsQuery.Count();

            int totalPages = (int)Math.Ceiling(
                (double)totalRecords / pageSize);

            // Keep the requested page within the valid range
            if (page < 1)
            {
                page = 1;
            }

            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            // Retrieve only the bookings for the current page
            var pagedBookings = bookingsQuery
                .OrderByDescending(b => b.BookingDate)
                .ThenByDescending(b => b.BookingId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var report = new BookingReportViewModel
            {
                Bookings = pagedBookings,

                SelectedStatus = status,
                SelectedEventId = eventId,

                Events = db.Events
                    .OrderBy(e => e.Title)
                    .Select(e => new SelectListItem
                    {
                        Value = e.EventId.ToString(),
                        Text = e.Title
                    })
                    .ToList(),

                TotalBookings = db.Bookings.Count(),

                PendingBookings = db.Bookings.Count(
                    b => b.Status == "Pending"),

                ConfirmedBookings = db.Bookings.Count(
                    b => b.Status == "Confirmed"),

                RejectedBookings = db.Bookings.Count(
                    b => b.Status == "Rejected"),

                CancelledBookings = db.Bookings.Count(
                    b => b.Status == "Cancelled")
            };

            // Pagination information for the view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            ViewBag.PageSize = pageSize;

            return View(report);
        }


        // GET: Bookings/ExportToExcel
        [Authorize(Roles = "Admin")]
        public ActionResult ExportToExcel(string status, int? eventId)
        {
            var bookingsQuery = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .AsQueryable();

            // Apply the same filters as the Reports page
            if (!string.IsNullOrEmpty(status))
            {
                bookingsQuery = bookingsQuery.Where(b => b.Status == status);
            }

            if (eventId.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.EventId == eventId.Value);
            }

            var bookings = bookingsQuery
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Booking Reports");

                // Column headings
                worksheet.Cell(1, 1).Value = "Booking ID";
                worksheet.Cell(1, 2).Value = "Event";
                worksheet.Cell(1, 3).Value = "Attendee";
                worksheet.Cell(1, 4).Value = "Email";
                worksheet.Cell(1, 5).Value = "Booking Date";
                worksheet.Cell(1, 6).Value = "Status";

                // Style headings
                var header = worksheet.Range("A1:F1");
                header.Style.Font.Bold = true;
                header.Style.Font.FontColor = XLColor.White;
                header.Style.Fill.BackgroundColor = XLColor.DarkBlue;

                // Booking records
                for (int i = 0; i < bookings.Count; i++)
                {
                    var booking = bookings[i];
                    int row = i + 2;

                    worksheet.Cell(row, 1).Value = booking.BookingId;
                    worksheet.Cell(row, 2).Value = booking.Event.Title;
                    worksheet.Cell(row, 3).Value =
                        booking.Attendee.FirstName + " " +
                        booking.Attendee.LastName;
                    worksheet.Cell(row, 4).Value = booking.Attendee.Email;
                    worksheet.Cell(row, 5).Value = booking.BookingDate;
                    worksheet.Cell(row, 5).Style.DateFormat.Format = "dd MMM yyyy";
                    worksheet.Cell(row, 6).Value = booking.Status;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "BookingReport.xlsx"
                    );
                }
            }
        }
        // GET: Bookings/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var userId = User.Identity.GetUserId();

            var bookingQuery = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .Include(b => b.ApplicationUser);

            Booking booking;

            if (User.IsInRole("Admin"))
            {
                // Admin can view any booking
                booking = bookingQuery.FirstOrDefault(b =>
                    b.BookingId == id);
            }
            else
            {
                // Standard users can only view their own bookings
                booking = bookingQuery.FirstOrDefault(b =>
                    b.BookingId == id &&
                    b.ApplicationUserId == userId);
            }

            if (booking == null)
                return HttpNotFound();

            return View(booking);
        }

        // GET: Bookings/Create
        public ActionResult Create()
        {
            PopulateDropdowns();

            var booking = new Booking
            {
                BookingDate = DateTime.Now,
                Status = "Pending"
            };

            return View(booking);
        }

        // POST: Bookings/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Booking booking)
        {
            booking.ApplicationUserId = User.Identity.GetUserId();
            booking.Status = "Pending";

            ModelState.Remove("ApplicationUserId");
            ModelState.Remove("Status");

            if (ModelState.IsValid)
            {
                var selectedEvent = db.Events.Find(booking.EventId);

                if (selectedEvent == null)
                {
                    ModelState.AddModelError("EventId", "Please select a valid event.");
                }
                else
                {
                    // Count bookings that occupy event spaces
                    int currentBookings = db.Bookings.Count(b =>
                        b.EventId == booking.EventId &&
                        (b.Status == "Pending" || b.Status == "Confirmed"));

                    if (currentBookings >= selectedEvent.Capacity)
                    {
                        ModelState.AddModelError("EventId",
                            "Sorry, this event is fully booked. Please select another event.");
                    }
                    else
                    {
                        if (booking.BookingDate == default(DateTime))
                            booking.BookingDate = DateTime.Now;

                        db.Bookings.Add(booking);
                        db.SaveChanges();

                        return RedirectToAction("Index");
                    }
                }
            }

            PopulateDropdowns();
            return View(booking);
        }


        // GET: Bookings/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var userId = User.Identity.GetUserId();

            var booking = db.Bookings.FirstOrDefault(b =>
                b.BookingId == id &&
                b.ApplicationUserId == userId);

            if (booking == null)
                return HttpNotFound();

            PopulateDropdowns();

            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Booking booking)
        {
            var userId = User.Identity.GetUserId();

            var existingBooking = db.Bookings.FirstOrDefault(b =>
                b.BookingId == booking.BookingId &&
                b.ApplicationUserId == userId);

            if (existingBooking == null)
                return HttpNotFound();

            // User ID is retained from the database
            ModelState.Remove("ApplicationUserId");

            if (ModelState.IsValid)
            {
                existingBooking.EventId = booking.EventId;
                existingBooking.AttendeeId = booking.AttendeeId;
                existingBooking.BookingDate = booking.BookingDate;
                

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            PopulateDropdowns();
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var userId = User.Identity.GetUserId();

            var booking = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.Attendee)
                .FirstOrDefault(b =>
                    b.BookingId == id &&
                    b.ApplicationUserId == userId);

            if (booking == null)
                return HttpNotFound();

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var userId = User.Identity.GetUserId();

            var booking = db.Bookings.FirstOrDefault(b =>
                b.BookingId == id &&
                b.ApplicationUserId == userId);

            if (booking != null)
            {
                db.Bookings.Remove(booking);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // POST: Bookings/Confirm

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Confirm(int id)
        {
            var booking = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.ApplicationUser)
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
                return HttpNotFound();

            if (booking.Status == "Pending")
            {
                booking.Status = "Confirmed";
                db.SaveChanges();

                try
                {
                    EmailService emailService = new EmailService();

                    string subject = "Your Event Booking Has Been Confirmed";

                    string body = "<h2>Booking Confirmed!</h2>" +
                                  "<p>Hello " + booking.ApplicationUser.FullName + ",</p>" +
                                  "<p>Your booking has been successfully confirmed.</p>" +
                                  "<p><strong>Event:</strong> " + booking.Event.Title + "</p>" +
                                  "<p><strong>Venue:</strong> " + booking.Event.Venue + "</p>" +
                                  "<p><strong>Event Date:</strong> " +
                                  booking.Event.EventDate.ToString("dd MMMM yyyy") + "</p>" +
                                  "<p><strong>Booking ID:</strong> " + booking.BookingId + "</p>" +
                                  "<p>We look forward to seeing you!</p>" +
                                  "<p>Event Management System</p>";

                    emailService.SendEmail(
                        booking.ApplicationUser.Email,
                        subject,
                        body
                    );

                    TempData["EmailMessage"] = "Booking confirmed and email notification sent.";
                }
                catch (Exception)
                {
                    TempData["EmailError"] = "The booking status was updated, but the email notification could not be sent.";
                }
            }

            return RedirectToAction("Manage");
        }



        // POST: Bookings/Reject

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Reject(int id)
        {
            var booking = db.Bookings
                .Include(b => b.Event)
                .Include(b => b.ApplicationUser)
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
                return HttpNotFound();

            if (booking.Status == "Pending")
            {
                booking.Status = "Rejected";
                db.SaveChanges();

                try
                {
                    EmailService emailService = new EmailService();

                    string subject = "Update Regarding Your Event Booking";

                    string body = "<h2>Booking Update</h2>" +
                                  "<p>Hello " + booking.ApplicationUser.FullName + ",</p>" +
                                  "<p>Unfortunately, your booking has been rejected.</p>" +
                                  "<p><strong>Event:</strong> " + booking.Event.Title + "</p>" +
                                  "<p><strong>Booking ID:</strong> " + booking.BookingId + "</p>" +
                                  "<p>Please contact the event administrator if you need further information.</p>" +
                                  "<p>Event Management System</p>";

                    emailService.SendEmail(
                        booking.ApplicationUser.Email,
                        subject,
                        body
                    );

                    TempData["EmailMessage"] = "Booking rejected and email notification sent.";
                }
                catch (Exception)
                {
                    TempData["EmailError"] = "The booking status was updated, but the email notification could not be sent.";
                }
            }

            return RedirectToAction("Manage");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            var userId = User.Identity.GetUserId();

            var booking = db.Bookings.FirstOrDefault(b =>
                b.BookingId == id &&
                b.ApplicationUserId == userId);

            if (booking == null)
                return HttpNotFound();

            if (booking.Status == "Pending" || booking.Status == "Confirmed")
            {
                booking.Status = "Cancelled";
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
