using System.Linq;
using System.Web.Mvc;
using UniversitySaaS.Models;

namespace UniversitySaaS.Controllers
{
    public class AccountController : Controller
    {
        private readonly UniversitySaaSContext _db = new UniversitySaaSContext();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "يرجى إدخال البريد الإلكتروني وكلمة المرور.";
                return View();
            }

            var cleanEmail = email.Trim();
            var user = _db.Users
                .FirstOrDefault(u => u.Email == cleanEmail && u.PasswordHash == password && u.IsActive);

            
             var tenant = (user == null || user.Role == "SuperAdmin") ? null : _db.Tenants.FirstOrDefault(t => t.TenantId == user.TenantId && t.IsActive);

            if (user == null || (user.Role != "SuperAdmin" && tenant == null))
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة أو المؤسسة غير نشطة.";
                return View();
            }

            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["UserRole"] = user.Role;

            Session["Role"] = user.Role;
            Session["TenantId"] = user.Role == "SuperAdmin" ? null : user.TenantId;
            Session["TenantName"] = tenant != null ? tenant.Name : "SuperAdmin";

            return RedirectToAction("Index", "Students");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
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