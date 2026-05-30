using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class SeatsModel
    {
        public static bool SaveSeat(int hallID, int row, int place, int type)
        {
            string query = "INSERT INTO tblSeats (fldHallID, fldRow, fldPlace, fldType) VALUES (@HallID, @Row, @Place, @Type)";
            var parameters = new Dictionary<string, object>
            {
                { "@HallID", hallID },
                { "@Row", row },
                { "@Place", place },
                { "@Type", type }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static List<Seat> GetHallSeats(int hallID)
        {
            string query = "SELECT * FROM tblSeats WHERE fldHallID = @HallID";
            var parameters = new Dictionary<string, object> { { "@HallID", hallID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<Seat> seats = new List<Seat>();
            foreach (DataRow dr in dt.Rows)
            {
                Seat seat = new Seat
                {
                    SeatID = int.Parse(dr["fldSeatID"].ToString()),
                    HallID = int.Parse(dr["fldHallID"].ToString()),
                    Row = int.Parse(dr["fldRow"].ToString()),
                    Place = int.Parse(dr["fldPlace"].ToString()),
                    Type = int.Parse(dr["fldType"].ToString())
                };
                seats.Add(seat);
            }

            return seats;
        }

        public static bool SeatIsExist(int seatID)
        {
            string query = "SELECT COUNT(1) FROM tblSeats WHERE fldSeatID = @SeatID";
            var parameters = new Dictionary<string, object> { { "@SeatID", seatID } };
            return Convert.ToInt32(MainModel.ExecuteScalar(query, parameters)) > 0;
        }
    }
}