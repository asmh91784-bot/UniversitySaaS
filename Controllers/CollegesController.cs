using System.Linq;
using System.Web.Mvc;
using UniversitySaaS.Models;
// أضف هنا namespace الموديلات والـ DbContext الخاص بمشروعك إذا لم يكن مستورداً تلقائياً

namespace UniversitySaaS.Controllers
{
    public class CollegesController : Controller
    {
        private readonly UniversitySaaSContext _db = new UniversitySaaSContext();

        private int? GetCurrentTenantId()
        {
            return Session["TenantId"] as int?;
        }

        // GET: Colleges
        public ActionResult Index()
        {
            int? tenantId = GetCurrentTenantId();
            bool isSuperAdmin = tenantId == null || (Session["Role"] != null && Session["Role"].ToString() == "SuperAdmin");
            if (tenantId == null && !isSuperAdmin)
                return RedirectToAction("Login", "Account");
            
            ViewBag.CurrentTenantName = Session["TenantName"] ?? $"مؤسسة #{tenantId}";
            var colleges = _db.Colleges
                .Where(C => isSuperAdmin || C.TenantId == tenantId)
                .OrderBy(c => c.CollegeId)
                .ToList();

            return View(colleges);
        }

        // GET: Colleges/Create
        public ActionResult Create()
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Colleges/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(College college)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            // فرض TenantId من الجلسة دائماً وليس من الفورم
            college.TenantId = tenantId.Value;

            if (ModelState.IsValid)
            {
                _db.Colleges.Add(college);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(college);
        }

        // GET: Colleges/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var college = _db.Colleges.Find(id.Value);
            if (college == null || college.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            return View(college);
        }

        // POST: Colleges/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(College college)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var existingCollege = _db.Colleges.Find(college.CollegeId);
            if (existingCollege == null || existingCollege.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                existingCollege.Name = college.Name;
                existingCollege.Code = college.Code;
                // TenantId يبقى كما هو ولا يُعدّل أبداً

                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(college);
        }

        // GET: Colleges/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var college = _db.Colleges.Find(id.Value);
            if (college == null || college.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            return View(college);
        }

        // POST: Colleges/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var college = _db.Colleges.Find(id);
            if (college == null || college.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            _db.Colleges.Remove(college);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _db.Dispose();
            base.Dispose(disposing);
        }
    }
}