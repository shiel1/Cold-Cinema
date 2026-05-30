using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class RatingsModel
    {
        public static int GetUserRatingInMovie(long userID, int movieID)
        {
            string query = "SELECT fldRating FROM tblRatings WHERE fldUserID = @UserID AND fldMovieID = @MovieID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID }, { "@MovieID", movieID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return 0;
            return int.Parse(dr["fldRating"].ToString());
        }

        public static bool SaveUserRatingInMovie(long userID, int movieID, int rating)
        {
            string query = "INSERT INTO tblRatings (fldUserID, fldMovieID, fldRating) VALUES (@UserID, @MovieID, @Rating)";
            var parameters = new Dictionary<string, object>
            {
                { "@UserID", userID },
                { "@MovieID", movieID },
                { "@Rating", rating }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static void DeleteUserRatingInMovie(long userID, int movieID)
        {
            string query = "DELETE FROM tblRatings WHERE fldUserID = @UserID AND fldMovieID = @MovieID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID }, { "@MovieID", movieID } };
            MainModel.ExecuteNonQuery(query, parameters);
        }

        public static List<Rating> GetRatingListByID(int movieID)
        {
            string query = "SELECT * FROM tblRatings WHERE fldMovieID = @MovieID";
            var parameters = new Dictionary<string, object> { { "@MovieID", movieID } };
            List<Rating> ratings = new List<Rating>();
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            foreach (DataRow dr in dt.Rows)
                ratings.Add(new Rating(long.Parse(dr["fldUserID"].ToString()), movieID, int.Parse(dr["fldRating"].ToString())));
            return ratings;
        }

        public static List<Rating> GetRatingListByUser(long userID)
        {
            string query = "SELECT * FROM tblRatings WHERE fldUserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID } };
            List<Rating> ratings = new List<Rating>();
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            foreach (DataRow dr in dt.Rows)
                ratings.Add(new Rating(userID, int.Parse(dr["fldMovieID"].ToString()), int.Parse(dr["fldRating"].ToString())));
            return ratings;
        }
    }
}