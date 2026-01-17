using EntityFrameworkConsoleApp.Models;
using EntityFrameworkConsoleApp.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)  //async Task x usi un await
        {
            var genreService = new GenreService();
            var filmService = new EFFilmService();

            //npm install  è un args
            //select GenreId, [Name] from dbo.Genre
            //using (var db = new TestDatabaseDbContext()) {
            //    db.Database.Log = (msg) => Console.WriteLine(msg);
            //    //db.Dayabase.Log = LogDbContextMex();   //cosi hai tutto debig di cosa fa all'interno 
            //    List <Genre> genreList = db.Genre.ToList();  //elenco di generi di type class Genre, seleziona tutti i campi senza filtri!!
            //    foreach (Genre genre in genreList) {
            //        Console.WriteLine("{0} {1}", genre.GenreId, genre.Name);
            //    }


            //}  //apre contesto db entityframework


            IEnumerable<SelectListItem> items = genreService.GetGenreEnumerable();
            var itemList = items.Where(e=>e.Value=="1").ToList();  //Take(1).ToList()  

            //var itemList2 = items
            //    .Where(e => e.Value == "1")
            //    .GroupBy(ee=> ee.Value)
            //    .Select(g=> new { g.Key, Count = g.Count() })
            //    //.Take(1)
            //    .ToList();  //Take(1).ToList() 

            var itemList3 = items
                .Where(e => e.Value == "1")
                .Take(1)
                .ToList();  //Take(1).ToList() 
                            //cosi gli diciamo esattamente dove deve interropersi!!



            //List<SelectListItem> genreList = genreService.GetGenreListItems();
            //foreach (SelectListItem genre in genreList) {
            //    Console.WriteLine("{0} {1}", genre.Value, genre.Text);
            //}

            List<Film> listFilm = filmService.GetFilmBySkipTake(1,4);
            var films = filmService.GetFilms();

            //senza await avrai Object Dispose Exception= obj su cui stiamo ancora effettuando operazioni è gia morto
            await filmService.AddFilm(new FilmViewModel()
            {
                Title = "VVV",
                ReleaseDate = new DateTime(2026, 7, 16),
                Genre = "Drama",
                Director = "1", // Id del regista
                Producer = "Warner Bros",
                Cast = new List<string> { "Actor One", "Actor Two", "Actor Three" }
            });
            //.GetAwaiter().GetResult();   //mondo single-threading, w .GetAwaiter().GetResult() è equivalente che mettere 'await' davanti a 'filmService.AddFilm()'
            //consiglio NON usare .GetAwaiter().GetResult()  !!cosi non rischi di sbagliare

            filmService.UpdateFilm(1, new FilmViewModel()
            {
                Title = "VVVUPDATED",
                ReleaseDate = new DateTime(2026, 7, 16),
                Genre = "Drama",
                Director = "1", // Id del regista
                Producer = "Warner Bros",
                Cast = new List<string> { "Actor One", "Actor Two", "Actor Three" }
            });


            Console.WriteLine("press any key to exit..");
            Console.ReadKey();
        }

        private static void LogDbContextMex(string msg) {
            Console.WriteLine(msg);
        }
    }
}
