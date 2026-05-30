using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class HomePageController
    {
        public static List<Movie> GetRecentMovies()
        {
            DataTable dt = MoviesModel.GetRecentMovies();

            List<Movie> recent = new List<Movie>();

            foreach (DataRow dr in dt.Rows)
            {
                Movie movie = new Movie(
                    int.Parse(dr["fldTMDbID"].ToString()),
                    dr["fldTitle"].ToString(),
                    int.Parse(dr["fldRuntime"].ToString()),
                    dr["fldReleaseDate"].ToString(),
                    long.Parse(dr["fldCompanyID"].ToString()),
                    dr["fldDescription"].ToString(),
                    dr["fldPosterPath"].ToString(),
                    DateTime.Parse(dr["fldInsertionDate"].ToString()));

                movie.SetCompany();

                recent.Add(movie);
            }

            return recent;
        }

        public static List<Screening> GetSuggestedScreenings(long userID)
        {
            List<Screening> allScreenings = ScreeningsModel.GetAllScreenings();
            User user = UsersModel.GetUserByUserID(userID);

            string userLocation;
            if (!String.IsNullOrEmpty(user.City) && user.City.LastIndexOf('=') > 0)
                    userLocation = user.City.Substring(user.City.LastIndexOf('=') + 2);
            else userLocation = user.City;

            List<Screening> userScreenings = allScreenings
                .Where(s => s.ScreeningTime > DateTime.Now) // Only future screenings
                .Where(s => s.Hall.Theater.Location == userLocation) // Filter by user location
                .GroupBy(s => s.MovieID)
                .Select(g => g.OrderBy(s => s.ScreeningTime).First()) // Earliest per movie
                .OrderBy(s => s.ScreeningTime) // Sort the final list by time
                .ToList();

            List<Screening> conservativeScreenings = allScreenings
                .Where(s => s.ScreeningTime > DateTime.Now) // Only future screenings
                .GroupBy(s => s.MovieID)
                .Select(g => g.OrderByDescending(s => s.ScreeningTime).First()) // Earliest per movie
                .OrderBy(s => s.ScreeningTime) // Sort the final list by time
                .ToList();

            if (userScreenings.Count > 2)
                return userScreenings;
            else return conservativeScreenings;
        }



        public static List<Movie> GetTopRatedMovies()
        {
            DataTable dt = MoviesModel.GetAllMovies();

            List<Movie> topRated = new List<Movie>();

            foreach (DataRow dr in dt.Rows)
            {
                Movie movie = new Movie(
                    int.Parse(dr["fldTMDbID"].ToString()),
                    dr["fldTitle"].ToString(),
                    int.Parse(dr["fldRuntime"].ToString()),
                    dr["fldReleaseDate"].ToString(),
                    long.Parse(dr["fldCompanyID"].ToString()),
                    dr["fldDescription"].ToString(),
                    dr["fldPosterPath"].ToString(),
                    DateTime.Parse(dr["fldInsertionDate"].ToString()));

                movie.LinkRatings();
                movie.CalculateAverageRating();

                topRated.Add(movie);
            }

            return topRated.Where(r => r.AverageRating >= 8).OrderByDescending(m => m.AverageRating).Take(16).ToList();
        }
    }
}