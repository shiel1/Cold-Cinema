using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class HallsModel
    {
        public static bool SaveHall(long theaterID, int hallNumber, int seatCount, out int hallID)
        {
            hallID = 0;
            string query = "INSERT INTO tblHalls (fldTheaterID, fldHallNumber, fldSeatCount) VALUES (@TheaterID, @HallNumber, @SeatCount)";
            var parameters = new Dictionary<string, object>
            {
                { "@TheaterID", theaterID },
                { "@HallNumber", hallNumber },
                { "@SeatCount", seatCount }
            };

            if (MainModel.ExecuteNonQuery(query, parameters) > 0)
            {
                hallID = GetHallID(theaterID, hallNumber);
                if (hallID == -1) return false; 
                return true;
            }
            return false;
        }

        public static Hall GetHallByHallID(int hallID)
        {
            string query = "SELECT * FROM tblHalls WHERE fldHallID = @HallID";
            var parameters = new Dictionary<string, object> { { "@HallID", hallID } };

            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            else
            {
                Hall hall = new Hall(long.Parse(dr["fldTheaterID"].ToString()), int.Parse(dr["fldHallNumber"].ToString()), int.Parse(dr["fldSeatCount"].ToString()), hallID);
                hall.LinkTheater();
                hall.LinkSeats();
                return hall;
            }
        }

        public static int GetHallID(long theaterID, int hallNumber)
        {
            string query = "SELECT fldHallID FROM tblHalls WHERE fldTheaterID = @TheaterID AND fldHallNumber = @HallNumber";
            var parameters = new Dictionary<string, object>
            {
                { "@TheaterID", theaterID },
                { "@HallNumber", hallNumber }
            };

            return int.TryParse(MainModel.ExecuteSingleRowQuery(query, parameters)?["fldHallID"]?.ToString(), out int id) ? id : -1;
        }


        public static List<Hall> GetTheaterHalls(long theaterID)
        {
            string query = "SELECT * FROM tblHalls WHERE fldTheaterID = @TheaterID";
            var parameters = new Dictionary<string, object> { { "@TheaterID", theaterID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<Hall> halls = new List<Hall>();
            foreach (DataRow dr in dt.Rows)
            {
                Hall hall = new Hall
                {
                    HallID = int.Parse(dr["fldHallID"].ToString()),
                    TheaterID = long.Parse(dr["fldTheaterID"].ToString()),
                    HallNumber = int.Parse(dr["fldHallNumber"].ToString()),
                    SeatCount = int.Parse(dr["fldSeatCount"].ToString())
                };
                hall.LinkSeats();
                halls.Add(hall);
            }

            return halls;
        }

        public static bool DeleteHall(int hallID)
        {
            string query = "DELETE FROM tblHalls WHERE fldHallID = @HallID";
            var parameters = new Dictionary<string, object> { { "@HallID", hallID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static int FindNextHallNumber(long theaterID)
        {
            string query = @"
                SELECT COALESCE(
                    (
                        SELECT h1.fldHallNumber + 1
                        FROM tblHalls h1
                        WHERE h1.fldTheaterID = @TheaterID
                          AND NOT EXISTS (
                              SELECT 1 FROM tblHalls h2
                              WHERE h2.fldTheaterID = h1.fldTheaterID
                                AND h2.fldHallNumber = h1.fldHallNumber + 1
                          )
                        ORDER BY h1.fldHallNumber
                        LIMIT 1
                    ), 1
                ) AS NextHallNumber;
            ";

            var parameters = new Dictionary<string, object> { { "@TheaterID", theaterID } };
            object result = MainModel.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }
    }
}