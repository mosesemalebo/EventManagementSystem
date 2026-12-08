
using EventManagementSystem.Models;
using System.Linq;
using System.Web.Mvc;

namespace EventManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ContactMessagesController : Controller
    {
        // GET: ContactMessages
        public ActionResult Index()
        {
            using (var db = new ApplicationDbContext())
            {
                var messages = db.ContactMessages
                    .OrderByDescending(m => m.SubmittedAt)
                    .ToList();

                return View(messages);
            }
        }

        // GET: ContactMessages/Details/5
        public ActionResult Details(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var message = db.ContactMessages.Find(id);

                if (message == null)
                {
                    return HttpNotFound();
                }

                return View(message);
            }
        }

        // POST: ContactMessages/MarkAsRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkAsRead(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var message = db.ContactMessages.Find(id);

                if (message == null)
                {
                    return HttpNotFound();
                }

                message.Status = "Read";
                db.SaveChanges();
            }

            TempData["MessageSuccess"] = "Message marked as read.";

            return RedirectToAction("Details", new { id = id });
        }

        // POST: ContactMessages/MarkAsReplied/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkAsReplied(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var message = db.ContactMessages.Find(id);

                if (message == null)
                {
                    return HttpNotFound();
                }

                message.Status = "Replied";
                db.SaveChanges();
            }

            TempData["MessageSuccess"] = "Message marked as replied.";

            return RedirectToAction("Details", new { id = id });
        }

        // GET: ContactMessages/Delete/5
        public ActionResult Delete(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var message = db.ContactMessages.Find(id);

                if (message == null)
                {
                    return HttpNotFound();
                }

                return View(message);
            }
        }

        // POST: ContactMessages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            using (var db = new ApplicationDbContext())
            {
                var message = db.ContactMessages.Find(id);

                if (message == null)
                {
                    return HttpNotFound();
                }

                db.ContactMessages.Remove(message);
                db.SaveChanges();
            }

            TempData["MessageSuccess"] = "Contact message deleted successfully.";

            return RedirectToAction("Index");
        }
    }
}
