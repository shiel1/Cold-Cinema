using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class GenresModel
    {
        public static DataTable GetGenres()
        {
            string query = "SELECT * FROM tblGenres";
            return MainModel.ExecuteMultiRowQuery(query);
        }

        public static DataTable GetUserGenres(long userID)
        {
            string query = "SELECT fldUserID, fldTMDbID, fldGenreName FROM tblGenres INNER JOIN tblUserGenres ON tblGenres.fldTMDbID = tblUserGenres.fldGenreID WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            return dt;
        }

        public static DataTable GetMovieGenres(int movieID)
        {
            string query = "SELECT fldMovieID, fldTMDbID, fldGenreName FROM tblGenres INNER JOIN tblMovieGenres ON tblGenres.fldTMDbID = tblMovieGenres.fldGenreID WHERE fldMovieID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", movieID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            return dt;
        }

        public static bool SaveUserGenre(long userID, int genreID)
        {
            string query = "INSERT INTO tblUserGenres (fldUserID, fldGenreID) VALUES (@ID, @GenreID);";
            var parameters = new Dictionary<string, object> { { "@ID", userID }, { "@GenreID", genreID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool DeleteUserGenres(long userID)
        {
            string query = "DELETE FROM tblUserGenres WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static List<Genre> GetUserGenresAsList(long userID)
        {
            DataTable dt = GetUserGenres(userID);
            List<Genre> list = new List<Genre>();
            foreach (DataRow dr  in dt.Rows)
            {
                list.Add(new Genre(int.Parse(dr["fldTMDbID"].ToString()), dr["fldGenreName"].ToString()));
            }
            return list;
        }

        public static List<Genre> GetGenresListByID(int movieID)
        {
            DataTable dt = GetMovieGenres(movieID);
            List<Genre> list = new List<Genre>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new Genre(int.Parse(dr["fldTMDbID"].ToString()), dr["fldGenreName"].ToString()));
            }
            return list;
        }
    }
}