using System;
using System.Linq;
using System.Web.Mvc;
using UniversitySaaS.Models;

namespace UniversitySaaS.Controllers
{
    public class TenantsController : Controller
    {
        private readonly UniversitySaaSContext _db = new UniversitySaaSContext();

        private bool IsLoggedIn()
        {
            return Session["UserId"]  != null;
        }

        private bool IsSuperAdmin()
        {
            return IsLoggedIn() && string.Equals(Session["UserRole"]?.ToString(), "SuperAdmin", StringComparison.OrdinalIgnoreCase);
        }

        public ActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (IsSuperAdmin())
            {
                var allTenants = _db.Tenants.OrderBy(t => t.TenantId).ToList();
                return View(allTenants);
            }

            int currentTenantId = (int)Session["TenantId"];
            var currentTenant = _db.Tenants.Where(t => t.TenantId == currentTenantId).ToList();
            return View(currentTenant);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!IsSuperAdmin())
            {
                return new HttpStatusCodeResult(403, "غير مصرح لك بإضافة مؤسسات جديدة.");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string name, string code, string adminName, string adminEmail, string adminPassword)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!IsSuperAdmin())
            {
                return new HttpStatusCodeResult(403, "غير مصرح لك بإضافة مؤسسات جديدة.");
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code) ||
                string.IsNullOrWhiteSpace(adminName) || string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                ViewBag.Error = "يرجى تعبئة جميع حقول المؤسسة وحساب المدير.";
                return View();
            }

            var cleanCode = code.Trim();
            var cleanEmail = adminEmail.Trim();

            if (_db.Tenants.Any(t => t.Code == cleanCode))
            {
                ViewBag.Error = "رمز المؤسسة (Code) مستخدم مسبقاً.";
                return View();
            }

            if (_db.Users.Any(u => u.Email == cleanEmail))
            {
                ViewBag.Error = "البريد الإلكتروني للمدير مستخدم مسبقاً.";
                return View();
            }

            var tenant = new Tenant
            {
                Name = name.Trim(),
                Code = cleanCode,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _db.Tenants.Add(tenant);
            _db.SaveChanges();

            var adminUser = new User
            {
                TenantId = tenant.TenantId,
                FullName = adminName.Trim(),
                Email = cleanEmail,
                PasswordHash = adminPassword,
                Role = "Admin",
                IsActive = true
            };

            _db.Users.Add(adminUser);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsSuperAdmin()) return new HttpStatusCodeResult(403);
            var tenant = _db.Tenants.Find(id);
            if (tenant == null) return HttpNotFound();
            return View(tenant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Tenant model)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsSuperAdmin()) return new HttpStatusCodeResult(403);
            if (!ModelState.IsValid) return View(model);
            var tenant = _db.Tenants.Find(model.TenantId);
            if (tenant == null) return HttpNotFound();
            tenant.Name = model.Name;
            tenant.Code = model.Code;
            tenant.IsActive = model.IsActive;
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsSuperAdmin()) return new HttpStatusCodeResult(403);
            var tenant = _db.Tenants.Find(id);
            if (tenant == null) return HttpNotFound();
            return View(tenant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (!IsSuperAdmin()) return new HttpStatusCodeResult(403);
            var tenant = _db.Tenants.Find(id);
            if (tenant != null)
            {
                var colleges = _db.Colleges.Where(c => c.TenantId == id).ToList();
                _db.Colleges.RemoveRange(colleges);

                // احذف مستخدمين المؤسسة أول
                var users = _db.Users.Where(u => u.TenantId == id).ToList();
                _db.Users.RemoveRange(users);

                _db.Tenants.Remove(tenant);
                _db.SaveChanges();
            }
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