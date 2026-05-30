using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static System.Collections.Specialized.BitVector32;

namespace ColdCinema.Controllers
{
    public static class MovieController
    {
        public static bool IsExistsByID(int tmdbID)
        {
            return MoviesModel.CheckMovieID(tmdbID);
        }

        public static Movie GetMovieByMovieID(int movieID)
        {
            return MoviesModel.GetMovieByMovieID(movieID);
        }

        public static int GetUserRatingInMovie(long userID, int movieID)
        {
            return RatingsModel.GetUserRatingInMovie(userID, movieID);
        }

        public static bool SaveUserRatingInMovie(long userID, int movieID, int rating)
        {
            RatingsModel.DeleteUserRatingInMovie(userID, movieID);
            return RatingsModel.SaveUserRatingInMovie(userID, movieID, rating);
        }
    }
}