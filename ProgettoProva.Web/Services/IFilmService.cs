using ProgettoProva.Web.Models.Film;

namespace ProgettoProva.Web.Services
{
    public interface IFilmService
    {
        void AddFilm(FilmViewModel film);
        FilmViewModel GetFilmById(int id);
    }
}