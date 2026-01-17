using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ProgettoProva.Web.Services
{
    public interface IGenreService
    {
        Task<List<SelectListItem>> GetGenreListItems();

    }
}