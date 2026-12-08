
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using EventManagementSystem.Models;

namespace EventManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AttendeesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Attendees
        public ActionResult Index()
        {
            var attendees = db.Attendees.ToList();
            return View(attendees);
        }

        // GET: Attendees/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Attendee attendee = db.Attendees.Find(id);

            if (attendee == null)
            {
                return HttpNotFound();
            }

            return View(attendee);
        }

        // GET: Attendees/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Attendees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                db.Attendees.Add(attendee);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(attendee);
        }

        // GET: Attendees/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Attendee attendee = db.Attendees.Find(id);

            if (attendee == null)
            {
                return HttpNotFound();
            }

            return View(attendee);
        }

        // POST: Attendees/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                var existingAttendee = db.Attendees.Find(attendee.AttendeeId);

                if (existingAttendee == null)
                {
                    return HttpNotFound();
                }

                existingAttendee.FirstName = attendee.FirstName;
                existingAttendee.LastName = attendee.LastName;
                existingAttendee.Email = attendee.Email;
                existingAttendee.Phone = attendee.Phone;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(attendee);
        }


        // GET: Attendees/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Attendee attendee = db.Attendees.Find(id);

            if (attendee == null)
            {
                return HttpNotFound();
            }

            return View(attendee);
        }

        // POST: Attendees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Attendee attendee = db.Attendees.Find(id);

            if (attendee == null)
            {
                return HttpNotFound();
            }

            db.Attendees.Remove(attendee);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
