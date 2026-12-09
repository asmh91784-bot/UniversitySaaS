using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using UniversitySaaS.Models;

namespace UniversitySaaS.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly UniversitySaaSContext _db = new UniversitySaaSContext();

        private int? GetCurrentTenantId()
        {
            return Session["TenantId"] as int?;
        }

        private void PopulateCollegesDropDown(int tenantId, object selectedCollege = null)
        {
            var tenantColleges = _db.Colleges
                .Where(c => c.TenantId == tenantId)
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.CollegeId = new SelectList(tenantColleges, "CollegeId", "Name", selectedCollege);
        }

        // GET: Departments
        public ActionResult Index()
        {
            int? tenantId = GetCurrentTenantId();
            bool isSuperAdmin = tenantId == null || ( Session["Role"] != null && Session["Role"].ToString() ==  "SuperAdmin");
            if (tenantId == null && !isSuperAdmin) 
                return RedirectToAction("Login", "Account");

            var departments = _db.Departments
                .Include(d => d.College)
                .Where(d => isSuperAdmin || d.TenantId == tenantId)
                .OrderBy(d => d.DepartmentId)
                .ToList();

            return View(departments);
        }

        // GET: Departments/Create
        public ActionResult Create()
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            PopulateCollegesDropDown(tenantId.Value);
            return View();
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Department department)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            // فرض TenantId من الجلسة دائماً
            department.TenantId = tenantId.Value;

            // التحقق من أن الكلية المختارة تابعة لنفس المؤسسة
            var college = _db.Colleges.Find(department.CollegeId);
            if (college == null || college.TenantId != tenantId.Value)
            {
                ModelState.AddModelError("CollegeId", "الكلية المختارة لا تتبع مؤسستك الحالية");
            }

            if (ModelState.IsValid)
            {
                _db.Departments.Add(department);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCollegesDropDown(tenantId.Value, department.CollegeId);
            return View(department);
        }

        // GET: Departments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var department = _db.Departments.Find(id.Value);
            if (department == null || department.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            PopulateCollegesDropDown(tenantId.Value, department.CollegeId);
            return View(department);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Department department)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var existingDept = _db.Departments.Find(department.DepartmentId);
            if (existingDept == null || existingDept.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            var college = _db.Colleges.Find(department.CollegeId);
            if (college == null || college.TenantId != tenantId.Value)
            {
                ModelState.AddModelError("CollegeId", "الكلية المختارة لا تتبع مؤسستك الحالية");
            }

            if (ModelState.IsValid)
            {
                existingDept.Name = department.Name;
                existingDept.CollegeId = department.CollegeId;
                // TenantId يبقى كما هو ولا يُعدّل أبداً

                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateCollegesDropDown(tenantId.Value, department.CollegeId);
            return View(department);
        }

        // GET: Departments/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var department = _db.Departments.Include(d => d.College).FirstOrDefault(d => d.DepartmentId == id.Value);
            if (department == null || department.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            return View(department);
        }

        // POST: Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int? tenantId = GetCurrentTenantId();
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var department = _db.Departments.Find(id);
            if (department == null || department.TenantId != tenantId.Value)
            {
                TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
                return RedirectToAction("Index");
            }

            _db.Departments.Remove(department);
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