using Horror_Cinema.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Horror_Cinema.Controllers
{
    public class GuestController : Controller
    {
        private readonly Horror_CinemaEntities db = new Horror_CinemaEntities();

        public ActionResult Start_Guest()
        {
            return View();
        }

        public ActionResult Catalog()
        {
            var films = db.Film.ToList();
            return View(films);
        }

        [HttpPost]
        public ActionResult Login(Visitor model)
        {
            if (!ModelState.IsValid)
                return View("Start_Guest", model);

            // Ищем посетителя
            var visitor = db.Visitor
                .FirstOrDefault(v => v.PassportVisitor == model.PassportVisitor && v.PasswordVisitor == model.PasswordVisitor);

            if (visitor != null)
            {
                FormsAuthentication.SetAuthCookie(visitor.PassportVisitor.ToString(), false);
                return RedirectToAction("Start_User", "User");
            }

            // Ищем админа
            var admin = db.Admin
                .FirstOrDefault(a => a.PassportAdmin == model.PassportVisitor && a.PasswordAdmin == model.PasswordVisitor);

            if (admin != null)
            {
                FormsAuthentication.SetAuthCookie(admin.PassportAdmin.ToString(), false);
                return RedirectToAction("Start_Admin", "Admin");
            }

            ModelState.AddModelError("", "Неверный номер паспорта или пароль");
            return View("Start_Guest", model);
        }

        public ActionResult Register()
        {
            return View();
        }
    }
}
