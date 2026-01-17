using EntityFrameworkConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Services
{
    public class GenreService
    {
        public List<SelectListItem> GetGenreListItems()
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);

                //IQueryable<Genre> query = db.Genre;

                return db.Genre.Select(g => new SelectListItem
                {
                    Value = g.Name,
                    Text = g.Name,
                }).ToList();  //good performances!!

                //List<Genre> genreList = db.Genre.ToList();
                //List<SelectListItem> items = new List<SelectListItem>();
                //foreach (Genre genre in genreList)
                //{
                //    items.Add(new SelectListItem
                //    {
                //        Value = genre.Name, //genre.GenreId.ToString(),
                //        Text = genre.Name
                //    });
                //}
                //return items;
            }
        }

        public IEnumerable<SelectListItem> GetGenreEnumerable() {
            yield return new SelectListItem()  //usiamo lo yield, ritorna collezzione di elementi SU RICHIESTA
            {
                Value = "1", Text = "Thriller",
            };  //x servire determinati elems su richiesta
            yield return new SelectListItem() { Value = "2", Text = "Romantic" };
            yield return new SelectListItem() { Value = "3", Text = "Adventure" };
            //yield break; //x interrompere method
            //catena di azioni su 1 solo ciclo
            //lo yield lo fai dentro un Ienumerable!
        }


    }
}
