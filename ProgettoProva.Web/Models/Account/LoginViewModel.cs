using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.Account
{
    public class LoginViewModel
    {

        [Required(ErrorMessage ="psw mandatory")]
        public string Username { get; set; }

        [DisplayName("your psw")]
        [Required(ErrorMessage = "{0} psw mandatory")]  //w {0} setta in auto text del display name!INFO
        public string Password { get; set; }

    }
}