using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.User
{
    public class UserViewModel
    {

        [Required(ErrorMessage = "Nome obbligatorio")]
        [RegularExpression(@"^([A-Za-z\- ]+)$",  //prof era "^([A-Za-z\\- ]+)$"
            ErrorMessage = "Il nome contiene caratteri non validi")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Cognome obbligatorio")]
        [RegularExpression(@"^([A-Za-z\- ]+)$",
            ErrorMessage = "Il cognome contiene caratteri non validi")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Username obbligatorio")]
        [MinLength(2, ErrorMessage = "Username troppo corto")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password obbligatoria")]
        [MinLength(8, ErrorMessage = "La password deve avere almeno 8 caratteri")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }

    //public class Password  //questo l'ha fatto un mio compagno, not so good
    //{
    //    public bool HasUpper { get; private set; } = false;
    //    public bool HasLower { get; set; } = false;
    //    public bool HasDigit { get; set; } = false;
    //    public bool HasSpecialChar { get; set; } = false;
    //}

}