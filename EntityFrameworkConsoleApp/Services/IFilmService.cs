using EntityFrameworkConsoleApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EntityFrameworkConsoleApp.Services
{
    public interface IFilmService
    {
        Task AddFilm(FilmViewModel film);
        FilmViewModel GetFilmById(int id);
        List<Film> GetFilmBySkipTake(int skip, int take);
        List<FilmDataGridItemViewModel> GetFilms();
        void UpdateFilm(int filmId, FilmViewModel film);
    }
}