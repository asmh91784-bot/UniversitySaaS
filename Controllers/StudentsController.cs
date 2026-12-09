using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using UniversitySaaS.Models;

namespace UniversitySaaS.Controllers
{
    public class StudentsController : Controller
    {
        private readonly UniversitySaaSContext _db = new UniversitySaaSContext();

        private bool IsLoggedIn()
        {
            return Session["UserId"] != null && Session["TenantId"] != null || Session["Role"] != null && Session["Role"].ToString() == "SuperAdmin" && Session["UserRole"] != null;
        }

        private int? CurrentTenantId()
        {
            return Session["TenantId"] as int ?;
        }

        private ActionResult DenyCrossTenantAccess()
        {
            TempData["ErrorMessage"] = "لا يمكنك الوصول إلى بيانات مؤسسة أخرى";
            return RedirectToAction("Index");
        }

        private void PopulateDepartmentsDropdown(int? tenantId, int? selectedId = null)
        {
            var departments = _db.Departments
                .Include(d => d.College)
                .Where(d => d.TenantId == tenantId)
                .OrderBy(d => d.Name)
                .Select(d => new
                {
                    d.DepartmentId,
                    DisplayName = d.College != null ? d.College.Name + " - " + d.Name : d.Name
                })
                .ToList();

            ViewBag.DepartmentId = new SelectList(departments, "DepartmentId", "DisplayName", selectedId);
        }

        public ActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int? tenantId = CurrentTenantId();
            bool isSuperAdmin = tenantId == null || (Session["Role"] != null && Session["Role"].ToString() == "SuperAdmin");
            var students = _db.Students
                .Include(s => s.Department)
                .Where(s => isSuperAdmin || s.TenantId == tenantId)
                .OrderBy(s => s.StudentId)
                .ToList();

            return View(students);
        }

        public ActionResult Details(int? id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            int? tenantId = CurrentTenantId();
            var student = _db.Students
                .Include(s => s.Department)
                .FirstOrDefault(s => s.StudentId == id.Value);

            if (student.TenantId !=tenantId)
            {
                return HttpNotFound();
            }

            if (student.TenantId != tenantId)
            {
                return DenyCrossTenantAccess();
            }

            return View(student);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            PopulateDepartmentsDropdown(CurrentTenantId());
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int? tenantId = CurrentTenantId();
            student.TenantId = tenantId.Value;
            ModelState.Remove("TenantId");

            bool validDepartment = _db.Departments.Any(d => d.DepartmentId == student.DepartmentId && d.TenantId == tenantId);
            if (!validDepartment)
            {
                ModelState.AddModelError("DepartmentId", "القسم المختار لا يتبع لمؤسستك.");
            }

            if (ModelState.IsValid)
            {
                _db.Students.Add(student);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDepartmentsDropdown(tenantId, student.DepartmentId);
            return View(student);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            int? tenantId = CurrentTenantId();
            var student = _db.Students.Find(id.Value);
            if (student == null)
            {
                return HttpNotFound();
            }

            if (student.TenantId != tenantId)
            {
                return DenyCrossTenantAccess();
            }

            PopulateDepartmentsDropdown(tenantId, student.DepartmentId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Student student)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int? tenantId = CurrentTenantId();
            var existingStudent = _db.Students.Find(student.StudentId);
            if (existingStudent == null)
            {
                return HttpNotFound();
            }

            if (existingStudent.TenantId != tenantId)
            {
                return DenyCrossTenantAccess();
            }

            bool validDepartment = _db.Departments.Any(d => d.DepartmentId == student.DepartmentId && d.TenantId == tenantId);
            if (!validDepartment)
            {
                ModelState.AddModelError("DepartmentId", "القسم المختار لا يتبع لمؤسستك.");
            }

            if (ModelState.IsValid)
            {
                existingStudent.DepartmentId = student.DepartmentId;
                existingStudent.StudentNumber = student.StudentNumber;
                existingStudent.FullName = student.FullName;
                existingStudent.Email = student.Email;
                existingStudent.EnrollmentYear = student.EnrollmentYear;
                existingStudent.TenantId = tenantId.Value ;

                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDepartmentsDropdown(tenantId, student.DepartmentId);
            return View(student);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            int? tenantId = CurrentTenantId();
            var student = _db.Students
                .Include(s => s.Department)
                .FirstOrDefault(s => s.StudentId == id.Value);

            if (student == null)
            {
                return HttpNotFound();
            }

            if (student.TenantId != tenantId)
            {
                return DenyCrossTenantAccess();
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            int? tenantId = CurrentTenantId();
            var student = _db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            if (student.TenantId != tenantId)
            {
                return DenyCrossTenantAccess();
            }

            _db.Students.Remove(student);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}