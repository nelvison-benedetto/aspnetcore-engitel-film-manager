using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.Home
{
    public class AboutViewModel
    {
        //[Required(ErrorMessage = "Username obbligatorio.")]
        public string Username { get; set; }

        //[DisplayName("La tua password")]
        //[Required(ErrorMessage = "{0} obbligatoria.")]
        public string Password { get; set; }

        //public string ErrorMex { get; set; }

    }
}