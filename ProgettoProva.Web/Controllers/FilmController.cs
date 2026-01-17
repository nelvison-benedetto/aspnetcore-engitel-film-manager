using ProgettoProva.Web.Exceptions;
using ProgettoProva.Web.Extensions;
using ProgettoProva.Web.Models.Film;
using ProgettoProva.Web.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ProgettoProva.Web.Controllers
{
    //TUTTO QUESTO E' FATTO USANDO ADO.NET, quand usi le Transaction usa using(), con EntityFrameWork saranno diverse le Transation sintassi. con Dapper(usa nel cofano ado.net) sara ulteriormente diverso.
    public class FilmController : Controller
    {

        //private const string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDatabase; Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;  // puoi anche usare multiple connection strs!!

        private readonly IFilmService _filmService;
        private readonly IGenreService _genreService;

        public FilmController()
        {
            //_filmService = filmService;
            //_genreService = genreService;
            _filmService = new AdoNetFilmService();
            _genreService = new AdoNetGenreService();
        }


        //private static List<FilmViewModel> films = new List<FilmViewModel>() {
        //new FilmViewModel() {
        //            Title = "Inception",
        //            ReleaseData = new DateTime(2026, 01, 01),
        //            Genre = "Science Fiction",
        //            Director = 1,
        //            Producer = "Emma Thomas",
        //            Cast = new List<string>() { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Ellen Page" }
        //}};

        //action
        public ActionResult Index()
        {
            //var films = new List<FilmViewModel>() {
            //    new FilmViewModel() {
            //        Title = "Inception",
            //        ReleaseData = new DateTime(2026, 01, 01),
            //        Genre = "Science Fiction",
            //        Director = 1,
            //        Producer = "Emma Thomas",
            //        Cast = new List<string>() { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Ellen Page" }
            //    },
            //    new FilmViewModel() {
            //        Title = "Inception",
            //        ReleaseData = new DateTime(2026, 01, 01),
            //        Genre = "Science Fiction",
            //        Director = 1,
            //        Producer = "Emma Thomas",
            //        Cast = new List<string>() { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Ellen Page" }
            //    },
            //};
            List<FilmViewModel> films = GetFilms();
            return View(films);
        }

        private List<FilmViewModel> GetFilms() {
            return films;
        }

        [HttpGet]
        public async Task<ActionResult> RegisterFilm() {

            ViewData["GenreListIems"] = await _genreService.GetGenreListItems();  //call method!!
            var film = new FilmViewModel()
            {
                Title = "Inception",
                ReleaseDate = new DateTime(2026, 01, 01),
                //Genre = "AZIONE",
                Director = "1",
                Producer = "Emma Thomas",
                Cast = new List<string>() { "Tom Hardy" }
            };
            return View("FormFilm", film );  //ma stai facendo una tua rules, ma .et vorrebbe invece che il nome della view e il nome del metodo coincidono!!!quindi in quel caso (COME DOVREBBE ESSERE!!), allora non c'è bisogno di scrivere here 'formfilms'
        }

        [HttpPost]
        public async Task<ActionResult> RegisterFilm(FilmViewModel film)
        {
            if(ModelState.IsValid)
            {
                //films.Add(film);
                _filmService.AddFilm(film);

                return Request.Form["AddAnother"] == "1" ? RedirectToAction("RegisterFilm") : RedirectToAction("Index");

                //if (Request.Form["AddAnother"] = "1") { //
                //    ModelState.Clear();  //non si fa di solito w mvc!!INFO  
                //    return RedirectToAction("RegisterFilm");
                //}
                //return RedirectToAction("Index");
            }
            //ModelState.AddModelError("", "c'è qualcosa che non va");
            ViewData["GenreListItem"] = await _genreService.GetGenreListItems();
            return View("FormFilm",film);
        }

        [HttpGet]
        public ActionResult EditFilm(int id)
        {
            ViewData["GenreListItems"]
        }

        

        private void BindParameters(SqlParameterCollection parameterCollection, object obj, string[] propertiesToExclude = null) {

            if (parameterCollection == null) {  //QUESTO IMPORTANTE FARLO SEMPRE!!!GRANDE AIUTO X DEBUG!!!altrimenti senza puoi cercare ore intere x il bug!!  xk in produzione probabilmente il numero di riga che segnala il bug sara sua una riga compeletamente diversa da dove è realmente nel code!!
                throw new ArgumentNullException(nameof(parameterCollection));  //anche qua usare nameof!! nameof si puo usare anche w i tipi!
            }
            if (obj == null)
            {    //QUESTO IMPORTANTE FARLO SEMPRE!!
                throw new ArgumentNullException("obj");
            }
            if (propertiesToExclude == null)
            {   //QUESTO IMPORTANTE FARLO SEMPRE!!
                throw new ArgumentNullException("propertiesToExclude");  
                //propertiesToExclude = new string [0];
                //ArgumentOutOfException  se esempio fai un controllo sulla .Length(), ect
            }
            if (obj == null) { return; }  //qusto magari lo fai al posto del if(obj == null)
            //quindi poi fare in realta quanti controlli vuoi, in prj big ci sono molti casi per catturare bug/exceptions

            //BindParameters(parameterCollection, obj, new string[0]);
            PropertyInfo[] properties = obj.GetType().GetProperties();
            if (propertiesToExclude == null) {
                propertiesToExclude = new string[0];
            }
            foreach (PropertyInfo prop in properties) {
                string paramName = prop.Name;
                //if (propertiesToExclude!= null && propertiesToExclude.Contains(paramName)) {
                //if (propertiesToExclude?.Contains(paramName)?? false) { 
                if (propertiesToExclude.Contains(paramName)) { 
                    continue;
                }
                object paramValue = prop.GetValue(obj, null);
                parameterCollection.AddWithValueOrDBNull(paramName, paramValue);
            }
        }


        //[HttpGet]
        //public ActionResult GetFilms() { 

        //}

        //private List<FilmViewModel> GetFilms()
        //{
        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (SqlCommand command = connection.CreateCommand())
        //        {
        //            command.CommandText = "select * from dbo.[Film]";
        //            command.CommandType = CommandType.Text;  //prende una stringa il db
        //            SqlDataReader reader = command.ExecuteReader();
        //            if (reader.Read())
        //            {
        //                string TitlePos = reader.GetOrdinal("Title");
        //                int ReleaseDatePos = reader.GetOrdinal("ReleaseDate");
        //                int DirectorPos = reader.GetOrdinal("Director");
        //                int ProducerPos = reader.GetOrdinal("Producer");

        //                do
        //                {

        //                }
        //                while (reader.Read());

        //            }
        //        }
        //    }
        //}

        //helper - 
        

        private void BindParameters(SqlParameterCollection parameterCollection, Dictionary<string, object> parameters)
        {
            foreach (KeyValuePair<string, object> parameter in parameters)
            {
                parameterCollection.AddWithValueOrDBNull(parameter.Key, parameter.Value);
            }
        }

        //action
        [HttpGet]
        public async Task<Action> EditFilm(int id) {
            ViewData["GenreListItem"] = await _genreService.GetGenreListItems();
            var film = new FilmViewModel()
            {
                Director = "xxxx",
                Producer = "yyyy",
                Title = "pppp",
                GenreId = 4,
                ReleaseData = new DateTime(2015, 01, 01),
                Cast = new List<string>() {"Tom Hardy" }
            };
            return View(film);
        }

        //action 
        [HttpPost]
        public async Task<Action> EditFilm(int id, FilmViewModel film)
        {
            ViewData["GenreListItems"] = _genreService.GetGenreListItems();
            try
            {
                FilmViewModel filmViewModel = _filmService.GetFilmById(id);
                return View(film);
            }
            catch(ResourceNotFoundException ex) {   //potresti anche togliere cmnq anche 'Exception ex' xk tutti gli errori cmnq ereditatno da Exception
                //throw new ResourceNotFoundException("", ex);  //cosi dici esattamente qua'è l'errore preciso
                return View("NotFound");  //xk è in folder 'shared'
            }

            if (!ModelState.IsInvalid)
            {
                ViewData["GenreListItem"] = _genreService.GetGenreListItems();
                return View(film);
            }
        }


        

    }
}