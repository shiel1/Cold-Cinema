using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Models
{
    public static class MainPromotersModel
    {
        private static readonly PromotersPortalReference.PromotersPortalService ppr = new PromotersPortalReference.PromotersPortalService();

        public static DataTable GetGenresTable()
        {
            return ppr.GetGenresTable();
        }

        public static bool AddMovie(int tmdbID, string title, int runtime, string releaseDate,
            long companyID,string description,string posterPath, Genre[] genres, Actor[] actors)
        {
            return ppr.AddMovie(tmdbID, title, runtime, releaseDate, companyID, description, posterPath, genres, actors);
        }

        public static Movie[] GetMoviesByCompanyID(long companyID)
        {
            return ppr.GetMoviesByCompanyID(companyID);
        }

        public static bool DeleteMovie(int tmdbID)
        {
            return ppr.DeleteMovie(tmdbID);
        }

        public static long? PromoterLogin(string username, string email, string password)
        {
            return ppr.PromoterLogin(username, email, password);
        }

        public static Company GetCompanyByUserId(long userID)
        {
            return ppr.GetCompanyByUserId(userID);
        }

        public static bool UpdateCompanyName(long companyID, string companyName)
        {
            return ppr.UpdateCompanyName(companyID, companyName);
        }

        public static long[] GetCompanyIDs()
        {
            return ppr.GetCompanyIDs();
        }
    }
}