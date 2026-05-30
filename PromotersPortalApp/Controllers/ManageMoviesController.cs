using PromotersPortalApp.Models;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Controllers
{
    public static class ManageMoviesController
    {
        public static List<Movie> GetMoviesByCompanyID(long companyID)
        {
            return MainPromotersModel.GetMoviesByCompanyID(companyID).ToList();
        }

        public static bool DeleteMovie(int tmdbID)
        {
            return MainPromotersModel.DeleteMovie(tmdbID);
        }
    }
}