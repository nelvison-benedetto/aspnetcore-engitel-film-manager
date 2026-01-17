using ProgettoProva.Web.Models.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgettoProva.Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult About()  //
        {
            //ViewBag.Message = "Your application description page.";
            var model = new AboutViewModel();
            //{
            //    Username = "TestUser",
            //    Password = "TestPassword"
            //};

            return View(model);
        }

        [HttpPost]
        public ActionResult About(AboutViewModel input){
            if (input.Username != "xx.xx") { ModelState.AddModelError("username", "username not valid"); }
            if (input.Password != "psw") { ModelState.AddModelError("psw", "psw not valid"); }

            if (ModelState.IsValid) { 
                return RedirectToAction("Index"); //va alla index (here row 12) se tutto ok
            }
            //if (input.Username == "xx.xx" && input.Password == "psw")  //here sfrutti property ErrorMex x settare il mex da renderizzare solo se credenziali errate. combinazione di GET +POST utile x debug di flow (quidi non utilizzi redirect ect)
            //{
            //    //return
            //}
            //else{
            //    //put.ErrorMex = "credenziali not valid";
            //    ModelState.AddModelError("Psw", "psw non corretta!");
            //}
            return View(input);
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}