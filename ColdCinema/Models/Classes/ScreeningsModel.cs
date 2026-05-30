using AngleSharp.Css.Values;
using ColdCinema.Models.Entities;
using ColdCinema.Views.WebPages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class ScreeningsModel
    {
        /// <summary>
        /// Retrieves a Screening by their ScreeningID.
        /// </summary>
        /// <param name="screeningID">The screeningID of the screening to retrieve.</param>
        /// <returns>A Screening object containing the screening's data, or null if the screening is not found.</returns>
        public static Screening GetScreeningByScreeningID(long screeningID)
        {
            string query = "SELECT * FROM tblScreenings WHERE fldScreeningID = @ScreeningID";
            var parameters = new Dictionary<string, object> { { "@ScreeningID", screeningID } };

            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            else
            {
                Screening screening = new Screening(int.Parse(dr["fldMovieID"].ToString()), int.Parse(dr["fldHallID"].ToString()), DateTime.Parse(dr["fldScreeningTime"].ToString()), int.Parse(dr["fldLength"].ToString()), decimal.Parse(dr["fldPrice"].ToString()), screeningID);
                screening.LinkMovie();
                screening.LinkHall();
                return screening;
            }
        }

        public static List<Screening> GetAllScreenings()
        {
            string query = "SELECT * FROM tblScreenings";
            DataTable dt = MainModel.ExecuteMultiRowQuery(query);

            List<Screening> screenings = new List<Screening>();
            foreach (DataRow dr in dt.Rows)
            {
                Screening screening = new Screening
                {
                    ScreeningID = long.Parse(dr["fldScreeningID"].ToString()),
                    MovieID = int.Parse(dr["fldMovieID"].ToString()),
                    HallID = int.Parse(dr["fldHallID"].ToString()),
                    ScreeningTime = DateTime.Parse(dr["fldScreeningTime"].ToString()),
                    Length = int.Parse(dr["fldLength"].ToString()),
                    Price = Decimal.Parse(dr["fldPrice"].ToString())
                };
                screening.LinkMovie();
                screening.LinkHall();
                screenings.Add(screening);
            }

            return screenings;
        }

        public static List<Screening> GetScreeningsByHallID(int hallID)
        {
            string query = "SELECT * FROM tblScreenings WHERE fldHallID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", hallID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<Screening> screenings = new List<Screening>();

            foreach (DataRow dr in dt.Rows)
            {
                Screening screening = new Screening
                {
                    ScreeningID = long.Parse(dr["fldScreeningID"].ToString()),
                    MovieID = int.Parse(dr["fldMovieID"].ToString()),
                    HallID = hallID,
                    ScreeningTime = DateTime.Parse(dr["fldScreeningTime"].ToString()),
                    Length = int.Parse(dr["fldLength"].ToString()),
                    Price = Decimal.Parse(dr["fldPrice"].ToString())
                };

                screening.LinkMovie();
                screenings.Add(screening);
            }
            
            return screenings;
        }

        public static bool DeleteAllScreenings(int hallID)
        {
            string query = "DELETE FROM tblScreenings WHERE fldHallID = @ID;";
            var parameters = new Dictionary<string, object> { { "@ID", hallID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool InsertScreening(Screening screening)
        {
            string query = "INSERT INTO tblScreenings (fldScreeningID, fldMovieID, fldHallID, fldScreeningTime, fldLength, fldPrice) VALUES (@ScreeningID, @MovieID, @HallID, @ScreeningTime, @Length, @Price)";
            var parameters = new Dictionary<string, object>
            {
                { "@ScreeningID", screening.ScreeningID},
                { "@MovieID", screening.MovieID },
                { "@HallID", screening.HallID },
                { "@ScreeningTime", screening.ScreeningTime },
                { "@Length", screening.Length },
                { "@Price", screening.Price }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}