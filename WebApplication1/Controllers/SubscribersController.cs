using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class SubscribersController : Controller
    {
        private GreekFlixDBContext db = new GreekFlixDBContext();

        // GET: Subscribers
        public ActionResult Index()
        {
            var subscriber = db.Subscriber.Include(s => s.Packages);
            return View(subscriber.ToList());
        }

        // GET: Subscribers/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // GET: Subscribers/Create
        public ActionResult Create()
        {
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name");
            return View();
        }

        // POST: Subscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Subscriber_ID,Subsciber_Name,Subscriber_Email,MonthsSubscribed,SubscriptionFee,Package_ID")] Subscriber mfiswa)
        {
            if (ModelState.IsValid)
            {
                mfiswa.Packages = db.Package.Find(mfiswa.Package_ID);
                mfiswa.calcSubFee();
                db.Subscriber.Add(mfiswa);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", mfiswa.Package_ID);
            return View(mfiswa);
        }

        // GET: Subscribers/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // POST: Subscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Subscriber_ID,Subsciber_Name,Subscriber_Email,MonthsSubscribed,SubscriptionFee,Package_ID")] Subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subscriber).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Package_ID = new SelectList(db.Package, "Package_ID", "Package_Name", subscriber.Package_ID);
            return View(subscriber);
        }

        // GET: Subscribers/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Subscriber subscriber = db.Subscriber.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // POST: Subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Subscriber subscriber = db.Subscriber.Find(id);
            db.Subscriber.Remove(subscriber);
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
