
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using EventManagementSystem.Models;

namespace EventManagementSystem.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();


        // GET: Events
        public ActionResult Index(string searchTerm, bool upcomingOnly = false)
        {
            var eventsQuery = db.Events.AsQueryable();

            // Search by event title or venue
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                eventsQuery = eventsQuery.Where(e =>
                    e.Title.Contains(searchTerm) ||
                    e.Venue.Contains(searchTerm));
            }

            // Show upcoming events only
            if (upcomingOnly)
            {
                eventsQuery = eventsQuery.Where(e =>
                    e.EventDate >= DateTime.Now);
            }

            var events = eventsQuery
                .OrderBy(e => e.EventDate)
                .ToList();

            // Existing booking count logic
            var bookingCounts = db.Bookings
                .Where(b => b.Status == "Pending" || b.Status == "Confirmed")
                .GroupBy(b => b.EventId)
                .Select(g => new
                {
                    EventId = g.Key,
                    Count = g.Count()
                })
                .ToDictionary(x => x.EventId, x => x.Count);

            ViewBag.BookingCounts = bookingCounts;

            // Preserve selected search and filter values
            ViewBag.SearchTerm = searchTerm;
            ViewBag.UpcomingOnly = upcomingOnly;

            return View(events);
        }



        // GET: Events/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Event eventItem = db.Events.Find(id);

            if (eventItem == null)
                return HttpNotFound();

            return View(eventItem);
        }

        // GET: Events/Create
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Create(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                eventItem.CreatedAt = DateTime.Now;

                db.Events.Add(eventItem);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(eventItem);
        }

        // GET: Events/Edit/5
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Event eventItem = db.Events.Find(id);

            if (eventItem == null)
                return HttpNotFound();

            return View(eventItem);
        }

        // POST: Events/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                var existingEvent = db.Events.Find(eventItem.EventId);

                if (existingEvent == null)
                    return HttpNotFound();

                existingEvent.Title = eventItem.Title;
                existingEvent.Description = eventItem.Description;
                existingEvent.Venue = eventItem.Venue;
                existingEvent.EventDate = eventItem.EventDate;
                existingEvent.Capacity = eventItem.Capacity;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(eventItem);
        }


        // GET: Events/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Event eventItem = db.Events.Find(id);

            if (eventItem == null)
                return HttpNotFound();

            return View(eventItem);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            Event eventItem = db.Events.Find(id);

            if (eventItem == null)
                return HttpNotFound();

            db.Events.Remove(eventItem);
            db.SaveChanges();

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
