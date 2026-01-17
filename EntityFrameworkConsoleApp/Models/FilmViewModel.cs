using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Models
{
    //i dati di questo FilmViewModel deve rispecchiare i types e properties di Film.cs(preso dal db)
    public class FilmViewModel
    {
        public int FilmId { get; set; }

        [Required(ErrorMessage = "campo obbligatorio")]
        public string Title { get; set; }

        [Required]
        public DateTime ReleaseDate { get; set; }

        //[Required]
        public string Genre { get; set; }

        [Required(ErrorMessage = "campo obbligatorio")]
        [MinLength(2, ErrorMessage = "Min {1} caratteri ")]  //x questo serve obbligatoriamente [Required] x works, cool here {1} , se fai invece {0} allora prederebbe il text che hai scritto nel [REquired]!!
        public string Director { get; set; }


        public string Producer { get; set; }

        [Required]
        public List<string> Cast { get; set; } = new List<string>();  //x evitare null reference exception

        public short GenreId { get; set; }
    }
}
