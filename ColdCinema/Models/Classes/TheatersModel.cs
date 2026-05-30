using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Xml.Linq;

namespace ColdCinema.Models.Classes
{
    public static class TheatersModel
    {
        public static DataTable GetAllTheaters()
        {
            string query = "SELECT * FROM tblTheaters";
            return MainModel.ExecuteMultiRowQuery(query);
        }

        public static Theater GetTheaterByID(long id)
        {
            string query = "SELECT * FROM tblTheaters WHERE fldTheaterID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", id } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);

            Theater theater = new Theater(
                    dr["fldTheaterName"].ToString(),
                    dr["fldLocation"].ToString(),
                    long.Parse(dr["fldTheaterManagerID"].ToString()),
                    dr["fldTheaterPhoto"].ToString(),
                    int.Parse(dr["fldHallCount"].ToString()),
                    int.Parse(dr["fldTotalCapacity"].ToString()),
                    long.Parse(dr["fldTheaterID"].ToString())
            );

            return theater;
        }

        public static bool SaveTheater(long theaterID, string theaterName, string location, long theaterManagerID, string theaterPhoto, int hallCount, int totalCapacity)
        {
            string query = "INSERT INTO tblTheaters (fldTheaterID, fldTheaterName, fldLocation, fldTheaterManagerID, fldTheaterPhoto, fldHallCount, fldTotalCapacity) VALUES (@TheaterID, @TheaterName, @Location, @TheaterManagerID, @TheaterPhoto, @HallCount, @TotalCapacity)";
            var parameters = new Dictionary<string, object>
            {
                { "@TheaterID", theaterID },
                { "@TheaterName", theaterName },
                { "@Location", location },
                { "@TheaterManagerID", theaterManagerID },
                { "@TheaterPhoto", theaterPhoto },
                { "@HallCount", hallCount },
                { "@TotalCapacity", totalCapacity },
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static int UpdateTheater(long theaterID, string name, string location, string photoPath)
        {
            string query = "UPDATE tblTheaters SET fldTheaterName = @TheaterName, fldLocation = @Location, fldTheaterPhoto = @TheaterPhoto WHERE fldTheaterID = @ID";
            var parameters = new Dictionary<string, object>
            {
                { "@TheaterName", name },
                { "@Location", location },
                { "@TheaterPhoto", photoPath },
                { "@ID", theaterID }
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }

        public static bool DeleteTheater(long theaterID)
        {
            string query = "DELETE FROM tblTheaters WHERE fldTheaterID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", theaterID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static long? GetTheaterIDByManager(long userID)
        {
            string query = "SELECT * FROM tblTheaters WHERE fldTheaterManagerID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            if (long.TryParse(MainModel.ExecuteSingleRowQuery(query, parameters)?["fldTheaterID"]?.ToString(), out long theaterID))
                return theaterID;
            else return null;
        }

        public static bool UpdateTheaterCapacity(long theaterID, int totalCapacity)
        {
            string query = "UPDATE tblTheaters SET fldTotalCapacity = @TotalCapacity WHERE fldTheaterID = @ID";
            var parameters = new Dictionary<string, object>
            {
                { "@TotalCapacity", totalCapacity },
                { "@ID", theaterID }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}