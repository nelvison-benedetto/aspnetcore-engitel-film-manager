using ProgettoProva.Web.Models.User;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
namespace ProgettoProva.Web.Controllers
{
    public class UserController : Controller
    {
        private static readonly char[] specialChar = new char[] { '$', '-', '_', '=' };

        // GET: User
        public ActionResult Index()
        {
            var users = new List<UserViewModel>
            {
                new UserViewModel { FirstName = "Mario", LastName = "Rossi", Username = "mrossi", Password = "password1" },
                new UserViewModel { FirstName = "Luigi", LastName = "Verdi", Username = "lverdi", Password = "password2" },
                new UserViewModel { FirstName = "Giulia", LastName = "Bianchi", Username = "gbianchi", Password = "password3" }
            };
            return View(); //chatgpt dice qui return View(users); (passi il model!)
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(UserViewModel input)
        {
            //bool[] passwordCheckRes = CheckPassword(input.Password);
            //bool hasUpper = passwordCheckRes[0];
            //bool hasLower = passwordCheckRes[1];
            //bool hasDigit = passwordCheckRes[2];
            //bool hasSpecialChar = passwordCheckRes[3];
            //if (!hasUpper)
            //{
            //    ModelState.AddModelError("Password", "Username non valido");
            //}
            //if (!hasLower)
            //{
            //    ModelState.AddModelError("Password", "Password non valida");
            //}
            //if (!hasDigit)
            //{
            //    ModelState.AddModelError("Password", "Password non valida");
            //}
            //if (!hasSpecialChar)
            //{
            //    ModelState.AddModelError("Password", "Password non valida" + string.Join("",specialChars));
            //}
            //return View(input);

            string errorMex = CheckPasswordError(input.Password);
            if (!string.IsNullOrEmpty(errorMex)) {
                //ModelState.AddModelError("Password",checkPswError(input.Password));
                ModelState.AddModelError("Password", "la psw deve almeno contenere almeno "+ errorMex);
            }
            //if(ModelState.IsValid)
            //{
            //    //salvataggio su db
            //    return RedirectToAction("Index", "Home");
            //}
            return View(input);

        }

        private string CheckPasswordError(string password)
        {
            bool[] passwordCheckResults = CheckPassword(password);
            bool upper = passwordCheckResults[0];
            bool lower = passwordCheckResults[1];
            bool number = passwordCheckResults[2];
            bool special = passwordCheckResults[3];
            string errorMessage = string.Empty;
            if (!upper)
            {
                errorMessage += " una maiuscola <br>";
            }
            if (!lower)
            {
                errorMessage += "La password deve contenere almeno una minuscola \n";
            }
            if (!number)
            {
                errorMessage += "La password deve contenere almeno un numero \n";
            }
            if (!special)
            {
                errorMessage += "La password deve contenere almeno carattere tra ( " + string.Join("", specialChar) + " )";
            }
            return errorMessage;
        }

        private bool[] CheckPassword(string password)
        {
            bool[] bools = new bool[4] { false, false, false, false };
            bool upper = false;
            bool lower = false;
            bool number = false;
            bool special = false;
            foreach (var c in password)
            {
                if (char.IsUpper(c))
                {
                    upper = true;
                }
                else if (char.IsLower(c))
                {
                    lower = true;
                }
                else if (char.IsDigit(c))
                {
                    number = true;
                }
                else if (specialChar.Any(sc => c == sc))
                {
                    special = true;
                }

                if (upper && lower && number && special)
                    break;
            }
            bools[0] = upper;
            bools[1] = lower;
            bools[2] = number;
            bools[3] = special;
            return bools;
        }

        //private ChangePassword CheckPassword2(string psw)
        //{

        //    //CheckPasswordResult var result = new CheckPassword(psw);

        //    foreach (char c in psw)
        //    {
        //        if (char.IsUpper(c))
        //        {
        //            hasUpper = true;
        //        }
        //        if (char.IsLower(c))
        //        {
        //            hasUpper = true;
        //        }
        //        if (char.IsDigit(c))
        //        {
        //            hasUpper = true;
        //        }
        //        foreach (char sc in specialChars)
        //        {
        //            if (c == sc)
        //            {
        //                hasSpecialChar = true;
        //            }
        //        }
        //        if (hasUpper && hasLower && hasDigit && hasSpecialChar)
        //        {
        //            break;
        //        }

        //    }
        //    bools[0] = hasUpper;
        //    bools[1] = hasLower;
        //    bools[2] = hasDigit;
        //    bools[3] = hasSpecialChar;
        //    return bools;

        //}

    }
}