using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class MoviesModel
    {
        /// <summary>
        /// Retrieves a movie by their MovieID.
        /// </summary>
        /// <param name="movieID">The movieID of the movie to retrieve.</param>
        /// <returns>A DiscoverMovie object containing the movie's data, or null if the movie is not found.</returns>
        public static Movie GetMovieByMovieID(int movieID)
        {
            string query = "SELECT * FROM tblMovies WHERE fldTMDbID = @MovieID";
            var parameters = new Dictionary<string, object> { { "@MovieID", movieID } };

            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            else
            {
                Movie movie = new Movie(int.Parse(dr["fldTMDbID"].ToString()), dr["fldTitle"].ToString(), int.Parse(dr["fldRuntime"].ToString()), dr["fldReleaseDate"].ToString(), long.Parse(dr["fldCompanyID"].ToString()), dr["fldDescription"].ToString(), dr["fldPosterPath"].ToString(), DateTime.Parse(dr["fldInsertionDate"].ToString()));
                movie.SetCompany();
                movie.LinkRatings();
                return movie;
            }
        }


        public static DataTable GetMoviesByCompanyID(long companyID)
        {
            string query = "SELECT * FROM tblMovies WHERE fldCompanyID = @CompanyID";
            var parameters = new Dictionary<string, object> { { "@CompanyID", companyID } };
            return MainModel.ExecuteMultiRowQuery(query, parameters);
        }


        public static bool CheckMovieID(int movieID)
        {
            string query = "SELECT COUNT(1) FROM tblMovies WHERE fldTMDbID = @MovieID";
            var parameters = new Dictionary<string, object> { { "@MovieID", movieID } };
            return Convert.ToInt32(MainModel.ExecuteScalar(query, parameters)) > 0;
        }


        public static int AddMovie(Movie movie)
        {
            string query = "INSERT INTO tblMovies (fldTMDbID, fldTitle, fldDescription, fldRuntime, fldPosterPath, fldReleaseDate, fldCompanyID) VALUES (@ID, @Title, @Description, @Runtime, @PosterPath, @ReleaseDate, @CompanyID)";
            var parameters = new Dictionary<string, object>
            {
                { "@ID", movie.TMDbID },
                { "@Title", movie.EntityName },
                { "@Description", movie.Description },
                { "@Runtime", movie.Runtime },
                { "@PosterPath", movie.PosterPath },
                { "@ReleaseDate", movie.ReleaseDate },
                { "@CompanyID", movie.CompanyID }
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }



        public static int UpdateMovie(Movie movie)
        {
            string query = "UPDATE tblMovies SET fldTitle = @Title, fldDescription = @Description, fldRuntime = @Runtime, fldPosterPath = @PosterPath, fldReleaseDate = @ReleaseDate, fldCompanyID = @CompanyID WHERE fldTMDbID = @ID";
            var parameters = new Dictionary<string, object>
            {
                { "@Title", movie.EntityName },
                { "@Description", movie.Description },
                { "@Runtime", movie.Runtime },
                { "@PosterPath", movie.PosterPath },
                { "@ReleaseDate", movie.ReleaseDate },
                { "@CompanyID", movie.CompanyID },
                { "@ID", movie.TMDbID }
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }


        public static int DeleteMovie(int movieID)
        {
            string query = "DELETE FROM tblMovies WHERE fldTMDbID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", movieID } };
            return MainModel.ExecuteNonQuery(query, parameters);
        }



        public static int AddMovieGenre(int movieID, int genreID)
        {
            string query = $"INSERT INTO tblMovieGenres (fldMovieID, fldGenreID) VALUES (@MovieID, @GenreID);";
            var parameters = new Dictionary<string, object>
            {
                { "@MovieID", movieID },
                { "GenreID", genreID },
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }

        public static int AddMovieActor(int movieID, int actorID)
        {
            string query = $"INSERT INTO tblMovieActors (fldMovieID, fldActorID) VALUES (@MovieID, @ActorID);";
            var parameters = new Dictionary<string, object>
            {
                { "@MovieID", movieID },
                { "@ActorID", actorID },
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }

        public static DataTable GetMovieIDs()
        {
            string query = "SELECT fldTMDbID FROM tblMovies";
            return MainModel.ExecuteMultiRowQuery(query);
        }

        public static DataTable GetAllMovies()
        {
            string query = "SELECT * FROM tblMovies";
            return MainModel.ExecuteMultiRowQuery(query);
        }


        public static DataTable GetMovieActors(int movieID)
        {
            string query = "SELECT fldMovieID, fldTMDbID, fldActorName, fldActorProfilePath FROM tblActors INNER JOIN tblMovieActors ON tblActors.fldTMDbID = tblMovieActors.fldActorID WHERE fldMovieID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", movieID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            return dt;
        }

        public static List<Actor> GetActorsListByID(int movieID)
        {
            DataTable dt = GetMovieActors(movieID);
            List<Actor> list = new List<Actor>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new Actor(int.Parse(dr["fldTMDbID"].ToString()), dr["fldActorName"].ToString(), dr["fldActorProfilePath"].ToString()));
            }
            return list;
        }

        public static List<Movie> GetMoviesListByCompanyID(long companyID)
        {
            string query = "SELECT * FROM tblMovies WHERE fldCompanyID = @CompanyID";
            var parameters = new Dictionary<string, object> { { "@CompanyID", companyID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<Movie> movies = new List<Movie>();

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

                movies.Add(movie);
            }

            return movies;
        }

        public static DataTable GetRecentMovies()
        {
            // Query to fetch movies inserted in the past 7 days
            string query7Days = "SELECT * FROM tblMovies WHERE fldInsertionDate >= DATETIME('now', '-7 days') ORDER BY fldInsertionDate DESC LIMIT 8";
            DataTable recentMovies = MainModel.ExecuteMultiRowQuery(query7Days);

            // If no recent movies found (empty DataTable), fetch the top 2 most recent movies regardless of insertion date
            if (recentMovies.Rows.Count < 3)
            {
                string queryTop2 = "SELECT * FROM tblMovies ORDER BY fldInsertionDate DESC LIMIT 3";
                recentMovies = MainModel.ExecuteMultiRowQuery(queryTop2);
            }

            return recentMovies;
        }

    }
}