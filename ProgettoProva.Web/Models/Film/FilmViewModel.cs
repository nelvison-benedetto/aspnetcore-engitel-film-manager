using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Models.Film
{
    public class FilmViewModel
    {
        public int FilmId { get; set; }

        [Required(ErrorMessage ="campo obbligatorio")]
        public string Title { get; set; }

        [Required(ErrorMessage = "campo obbligatorio")]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Campo obbligatorio")]
        public short GenreId { get; set; }

        [Required(ErrorMessage = "campo obbligatorio")]
        [MinLength(2, ErrorMessage ="Min {1} caratteri ")]  //x questo serve obbligatoriamente [Required] x works, cool here {1} , se fai invece {0} allora prederebbe il text che hai scritto nel [REquired]!!
        public string Director { get; set; }

        [MinLength(2, ErrorMessage = "Min. {1} caratteri")]
        public string Producer { get; set; }

        public List<string> Cast { get; set; } = new List<string>();  //x evitare null reference exception

    }
}