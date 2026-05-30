using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class PromotersPortalController
    {
        public static long? PromoterLogin(string username, string email, string password)
        {
            return UsersModel.CheckCredentials(username, email, password);
        }

        public static Company GetCompanyIdByUserId(long userID)
        {
            return CompaniesModel.GetCompanyByUserId(userID);
        }

        public static List<Movie> GetMoviesByCompanyID(long companyID)
        {
            DataTable moviesTable = MoviesModel.GetMoviesByCompanyID(companyID);
            List<Movie> movies = new List<Movie>();

            foreach (DataRow dr in moviesTable.Rows)
            {
                string posterPath = dr["fldPosterPath"].ToString();
                if (posterPath == "../Images/SourceLibrary/defaultMovie.jpg")
                    posterPath = "../Images/defaultMovie.jpg";

                Movie movie = new Movie(
                    int.Parse(dr["fldTMDbID"].ToString()),
                    dr["fldTitle"].ToString(),
                    int.Parse(dr["fldRuntime"].ToString()),
                    dr["fldReleaseDate"].ToString(),
                    long.Parse(dr["fldCompanyID"].ToString()),
                    dr["fldDescription"].ToString(),
                    posterPath,
                    DateTime.Parse(dr["fldInsertionDate"].ToString()));

                movie.LinkRatings();
                movie.CalculateAverageRating();

                movies.Add(movie);
            }

            return movies;
        }

        public static bool AddMovie(Movie movie)
        {
            if (MoviesModel.CheckMovieID(movie.TMDbID)) return false;
            if (MoviesModel.AddMovie(movie) == 0) return false;

            List<Actor> actors = movie.Actors;
            foreach (Actor actor in actors)
            {
                if (!ActorsModel.IsActorExists(actor.TMDbID))
                    ActorsModel.AddActor(actor.TMDbID, actor.EntityName, actor.ActorProfilePath);

                if (MoviesModel.AddMovieActor(movie.TMDbID, actor.TMDbID) == 0) return false;
            }

            List<Genre> genres = movie.Genres;
            foreach (Genre genre in genres)
                if (MoviesModel.AddMovieGenre(movie.TMDbID, genre.TMDbID) == 0) return false;

            return true;
        }

        public static bool DeleteMovie(int movieID)
        {
            return MoviesModel.DeleteMovie(movieID) > 0;
        }

        public static DataTable GetGenresTable()
        {
            return GenresModel.GetGenres();
        }

        public static long[] GetCompanyIDs()
        {
            return CompaniesModel.GetAllCompanies().AsEnumerable().Select(row => (long)row["fldCompanyID"]).ToArray();
        }

        public static bool UpdateCompanyName(long companyID, string companyName)
        {
            return CompaniesModel.UpdateCompanyName(companyID, companyName);
        }
    }
}