using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class SchedulerManagerController
    {
        public static long? GetTheaterIDByManager(long userID)
        {
            return TheatersModel.GetTheaterIDByManager(userID);
        }


        public static List<Theater> GetAllTheaters()
        {
            DataTable theatersTable = TheatersModel.GetAllTheaters();
            List<Theater> theaters = new List<Theater>();

            foreach (DataRow dr in theatersTable.Rows)
                theaters.Add(new Theater(
                    dr["fldTheaterName"].ToString(),
                    dr["fldLocation"].ToString(),
                    long.Parse(dr["fldTheaterManagerID"].ToString()),
                    dr["fldTheaterPhoto"].ToString(),
                    int.Parse(dr["fldHallCount"].ToString()),
                    int.Parse(dr["fldTotalCapacity"].ToString()),
                    long.Parse(dr["fldTheaterID"].ToString())
                ));

            return theaters;
        }


        public static Theater GetOneTheater(long theaterID)
        {
            return TheatersModel.GetTheaterByID(theaterID);
        }


        public static List<Hall> GetAllHalls(long theaterID)
        {
            return HallsModel.GetTheaterHalls(theaterID);
        }


        public static List<Screening> GetScreeningByHallID(int hallID)
        {
            return ScreeningsModel.GetScreeningsByHallID(hallID);
        }


        public static List<Movie> GetAllMovies()
        {
            DataTable dt = MoviesModel.GetAllMovies();
            List<Movie> allMovies = new List<Movie>();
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

                movie.LinkGenres();
                movie.LinkActors();
                movie.LinkRatings();
                movie.CalculateAverageRating();

                allMovies.Add(movie);
            }
            return allMovies;
        }

        public static bool InsertScreenings(int hallID, List<Screening> screenings)
        {
            ScreeningsModel.DeleteAllScreenings(hallID);

            foreach (Screening screening in screenings)
                if (!ScreeningsModel.InsertScreening(screening)) return false;

            return true;
        }
    }
}