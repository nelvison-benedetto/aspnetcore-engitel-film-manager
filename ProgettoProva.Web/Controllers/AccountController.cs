using ProgettoProva.Web.Models.Account;
using ProgettoProva.Web.Models.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgettoProva.Web.Controllers
{
    //questa creata w dx> new controller>mvc 5 empty. DA FARE COSI XK ti crea (eg.here creato AccountController) anche auto new folder 'Account' in views
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            //ViewBag.Message = "Your application description page.";
            var model = new LoginViewModel();
            //{
            //    Username = "TestUser",
            //    Password = "TestPassword"
            //};
            return View(model);
        }

        [HttpPost]
        public ActionResult About(LoginViewModel input)
        {
            if (input.Username != "xx.xx") { ModelState.AddModelError("username", "username not valid"); }
              //al posto di xx un nome utente puo essere nelvison.benedetto
            if (input.Password != "psw") { ModelState.AddModelError("psw", "psw not valid"); }

            if (ModelState.IsValid)
            {
                return RedirectToAction("Index", "Home"); //va alla index di controller Homecontroller (there row 12) se tutto ok
            }

            return View(input);
        }

    }
}