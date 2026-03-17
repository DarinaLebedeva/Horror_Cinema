using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Horror_Cinema.Models;

namespace Horror_Cinema.Controllers
{
    public class UserController : Controller
    {
        private readonly Horror_CinemaEntities db = new Horror_CinemaEntities();

        public ActionResult Start_User()
        {
            // Передаём список сущностей Film (каждый элемент имеет FilmTitle и FilmPrice)
            var films = db.Film.ToList();
            ViewBag.Films = films;
            return View();
        }

        [HttpPost]
        public ActionResult Login_User(int PassportVisitor, string PasswordVisitor)
        {
            var user = db.Visitor.FirstOrDefault(u => u.PassportVisitor == PassportVisitor && u.PasswordVisitor == PasswordVisitor);
            if (user != null)
            {
                FormsAuthentication.SetAuthCookie(user.PassportVisitor.ToString(), false);
                return RedirectToAction("Start_User", "User");
            }

            var admin = db.Admin.FirstOrDefault(a => a.PassportAdmin == PassportVisitor && a.PasswordAdmin == PasswordVisitor);
            if (admin != null)
            {
                FormsAuthentication.SetAuthCookie(admin.PassportAdmin.ToString(), false);
                return RedirectToAction("Start_Admin", "Admin");
            }

            ModelState.AddModelError("", "Неправильный номер паспорта или пароль");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BuyTicket(string filmTitle)
        {
            if (string.IsNullOrEmpty(filmTitle))
            {
                TempData["PurchaseMessage"] = "Выберите фильм.";
                return RedirectToAction("Start_User");
            }

            var film = db.Film.FirstOrDefault(f => f.FilmTitle == filmTitle);
            if (film == null)
            {
                TempData["PurchaseMessage"] = "Фильм не найден.";
                return RedirectToAction("Start_User");
            }

            var rand = new Random();
            int ticketNumber;
            do
            {
                ticketNumber = rand.Next(100000, 999999);
            } while (db.Ticket.Any(t => t.TicketNumber == ticketNumber));

            int hallNumber = rand.Next(1, 5);

            var ticket = new Ticket
            {
                TicketNumber = ticketNumber,
                FilmTitleTicket = film.FilmTitle,
                HallNumber = hallNumber
            };

            db.Ticket.Add(ticket);
            db.SaveChanges();

            TempData["PurchaseMessage"] = $"Билет на «{film.FilmTitle}» (цена {film.FilmPrice:C}) оформлен. Номер билета: {ticketNumber}. Билет отправлен на вашу почту, оплата там же.";
            return RedirectToAction("Start_User");
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Start_Guest", "Guest");
        }
    }
}
