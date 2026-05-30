using PromotersPortalApp.Models;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Controllers
{
    public static class AddMovieController
    {
        public static DataTable GetGenresTable()
        {
            return MainPromotersModel.GetGenresTable();
        }

        public static bool AddMovie(int tmdbID, string title, int runtime, string releaseDate, long companyID, string description, string posterPath, Genre[] genres, Actor[] actors)
        {
            return MainPromotersModel.AddMovie(tmdbID, title, runtime, releaseDate, companyID, description, posterPath, genres, actors);
        }
    }
}