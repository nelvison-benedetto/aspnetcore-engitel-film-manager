using EntityFrameworkConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Services
{
    public class AdoNetFilmService : IFilmService
    {
        public List<Film> GetFilmBySkipTake(int skip, int take)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Debug.WriteLine(msg);  //x debug!!
                return db.Film.Skip(skip).Take(take).ToList();  //ti consiglia di aggiungere anche .OrderBy, ma cmnq di default sono gia ordinati x id
            }
        }

        public List<FilmDataGridItemViewModel> GetFilms()
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);

                Dictionary<int, FilmDataGridItemViewModel> films = db.Film
                    .Select(f => new FilmDataGridItemViewModel
                    {
                        FilmId = f.FilmId,
                        Title = f.Title,
                        ReleaseDate = f.ReleaseDate,
                        Director = f.Director,
                        Producer = f.Producer,
                        Genre = f.Genre.Name,
                        Cast = f.Actor.Select(a => a.Name).ToList()
                    })
                    .ToDictionary(f => f.FilmId);

                var actors = db.Actor
                    .Select(a => new
                    {
                        a.FilmId,
                        a.Name
                    }).AsEnumerable();  //!!

                foreach (var actor in actors)
                {
                    if (films.TryGetValue(actor.FilmId, out var film))
                    {
                        film.Cast.Add(actor.Name);
                    }
                }
                return films.Values.ToList();
                //pero come query mi genera 1 riga x soluzione unique, quindi attenzione xk magari su db vero avrai taaantissime rows result of query


                //TUTTO QUESTO E ANCHE PIU OTTIMIZATO RISPETTO A ADO.NET puro!!


                //return db.Film
                //    .Select(f=>new FilmDataGridItemViewModel { 
                //        FilmId = f.FilmId,
                //        Title = f.Title,
                //        ReleaseDate = f.ReleaseDate,
                //        Director = f.Director,
                //        Producer = f.Producer,
                //        Genre = f.Genre.Name,
                //        Cast = f.Actor.Select(a=>a.Name).ToList()
                //    })

            }
        }

        public async Task AddFilm(FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);
                var newFilm = new Film()
                {
                    Title = film.Title,
                    ReleaseDate = film.ReleaseDate??throw new ArgumentException("film.releaseDate is null", nameof(film)),
                    Director = film.Director,
                    Producer = film.Producer,
                    GenreId = film.GenreId,
                    CreationDate = DateTime.Now,
                    Actor = film.Cast.Select(actorName => new Actor()
                    {
                        Name = actorName,
                        CreationDate = DateTime.Now
                    }).ToList()
                };
                //foreach (string actorName in film.Cast) {
                //    newFilm.Actor.Add(new Actor() { Name = actorName });
                //}  questa è l'alternativa x settare il Actor

                db.Film.Add(newFilm);
                await db.SaveChangesAsync();  //SEMPRE AWAIT!! SEMPRE se no ritorna dato senza aspettare!!
                //fa anche auto la Transaction, xk capisce che c'è piu di 1 valore, quindi o tutti hanno success o tutti falliscono

            }
        }

        public void UpdateFilm(int filmId, FilmViewModel film)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);
                Film existingFilm = db.Film.Include("Actor").FirstOrDefault(f => f.FilmId == filmId);
                //è una select* da Film e Actor x key, left join film-actor
                if (existingFilm != null)
                {
                    existingFilm.Title = film.Title;
                    existingFilm.ReleaseDate = film.ReleaseDate ?? throw new ArgumentException("film.releaseDate is null", nameof(film));
                    existingFilm.Director = film.Director;
                    existingFilm.Producer = film.Producer;
                    existingFilm.GenreId = film.GenreId;
                    db.Actor.RemoveRange(existingFilm.Actor);
                    foreach (string actorName in film.Cast)
                    {
                        existingFilm.Actor.Add(new Actor() { Name = actorName, CreationDate = DateTime.Now });
                    }
                    db.SaveChanges();
                }
            }

        }

        public FilmViewModel GetFilmById(int id)
        {
            using (var db = new TestDatabaseDbContext())
            {
                db.Database.Log = (msg) => Console.WriteLine(msg);
                var film = db.Film
                    .Where(f => f.FilmId == id)
                    .Select(f => new FilmViewModel()
                    {
                        Title = f.Title,
                        ReleaseDate = f.ReleaseDate,
                        Director = f.Director,
                        Producer = f.Producer,
                        GenreId = f.GenreId,
                        Cast = f.Actor.Select(a => a.Name).ToList()
                    })
                    .FirstOrDefault();
                //film.Cast = db.Actor.Where(a=>a.FilmId == id).Select(a=>a.Name).ToList();
                return film;
            }
        }


    }
}
