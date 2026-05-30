using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ColdCinema.WebServices
{
    /// <summary>
    /// Summary description for PromotersPortalService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class PromotersPortalService : System.Web.Services.WebService
    {
        [WebMethod]
        public long? PromoterLogin(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email address.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            return PromotersPortalController.PromoterLogin(username, email, password);
        }

        [WebMethod]
        public Company GetCompanyByUserId(long userID)
        {
            if (userID <= 0)
                throw new ArgumentException("UserID must be a positive number.");

            return PromotersPortalController.GetCompanyIdByUserId(userID);
        }

        [WebMethod]
        public List<Movie> GetMoviesByCompanyID(long companyID)
        {
            if (companyID <= 0)
                throw new ArgumentException("CompanyID must be a positive number.");

            return PromotersPortalController.GetMoviesByCompanyID(companyID);
        }

        [WebMethod]
        public bool AddMovie(int tmdbID, string title, int runtime, string releaseDate, long companyID, string description, string posterPath, Genre[] genres, Actor[] actors)
        {
            if (tmdbID <= 0)
                throw new ArgumentException("TMDB ID must be a positive number.");
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Movie title cannot be empty.");
            if (runtime <= 0)
                throw new ArgumentException("Runtime must be a positive number.");
            if (string.IsNullOrWhiteSpace(releaseDate) || !DateTime.TryParse(releaseDate, out _))
                throw new ArgumentException("Invalid release date.");
            if (companyID <= 0)
                throw new ArgumentException("Company ID must be a positive number.");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.");
            if (genres == null || genres.Length == 0)
                throw new ArgumentException("At least one genre must be provided.");
            if (actors == null || actors.Length == 0)
                throw new ArgumentException("At least one actor must be provided.");

            Movie movie = new Movie(tmdbID, title, runtime, releaseDate, companyID, description, posterPath)
            {
                Genres = genres.ToList(),
                Actors = actors.ToList()
            };
            return PromotersPortalController.AddMovie(movie);
        }

        [WebMethod]
        public bool DeleteMovie(int movieID)
        {
            if (movieID <= 0)
                throw new ArgumentException("Movie ID must be a positive number.");

            return PromotersPortalController.DeleteMovie(movieID);
        }

        [WebMethod]
        public DataTable GetGenresTable()
        {
            return PromotersPortalController.GetGenresTable();
        }

        [WebMethod]
        public long[] GetCompanyIDs()
        {
            return PromotersPortalController.GetCompanyIDs();
        }

        [WebMethod]
        public bool UpdateCompanyName(long companyID, string companyName)
        {
            if (companyID <= 0)
                throw new ArgumentException("Company ID must be a positive number.");
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("Company name cannot be empty.");

            return PromotersPortalController.UpdateCompanyName(companyID, companyName);
        }
    }
}
