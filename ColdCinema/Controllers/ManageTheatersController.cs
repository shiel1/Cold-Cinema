using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using ColdCinema.Views.WebPages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class ManageTheatersController
    {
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

        public static List<User> GetAllUsers()
        {
            DataTable dt = UsersModel.GetAllUsers();
            List<User> users = new List<User>();
            foreach (DataRow dr in dt.Rows)
            {
                int role = int.Parse(dr["fldRoleID"].ToString());
                if (role == 2)
                    users.Add(new User(
                        dr["fldUsername"].ToString(),
                        dr["fldPassword"].ToString(),
                        dr["fldEmail"].ToString(),
                        int.Parse(dr["fldRoleID"].ToString()),
                        DateTime.Parse(dr["fldRegistrationDate"].ToString()),
                        dr["fldCity"].ToString(),
                        long.Parse(dr["fldUserID"].ToString())
                    ));
            }
            return users;
        }

        public static Theater GetTheaterByID(long id)
        {
            Theater theater = TheatersModel.GetTheaterByID(id);
            theater.LinkHalls();
            return theater;
        }

        public static bool UpdateTheater(long theaterID, string name, string location, string photoPath)
        {
            return TheatersModel.UpdateTheater(theaterID, name, location, photoPath) > 0;
        }

        public static bool InsertTheater(Theater theater)
        {
            UsersModel.ChangeRoleID(theater.TheaterManagerID, 5);
            return TheatersModel.SaveTheater(theater.TheaterID, theater.TheaterName, theater.Location, theater.TheaterManagerID, theater.TheaterPhoto, theater.HallCount, theater.TotalCapacity);
        }

        public static bool DeleteTheater(long theaterID)
        {
            UsersModel.ChangeRoleID(TheatersModel.GetTheaterByID(theaterID).TheaterManagerID, 2);
            return TheatersModel.DeleteTheater(theaterID);
        }

        public static bool InsertHalls(List<Hall> halls)
        {
            foreach (Hall hall in halls)
            {
                if (HallsModel.SaveHall(hall.TheaterID, hall.HallNumber, hall.SeatCount, out int hallID))
                {
                    hall.HallID = hallID;
                    foreach (Seat seat in hall.Seats)
                        if (!SeatsModel.SaveSeat(hallID, seat.Row, seat.Place, seat.Type)) return false;
                }
                else return false;
            }
            return true;
        }

        public static long? GetTheaterIDByManager(long userID)
        {
            return TheatersModel.GetTheaterIDByManager(userID);
        }

        public static bool UpdateTheaterHalls(Hall hall, int totalCapacity)
        {
            if (HallsModel.SaveHall(hall.TheaterID, hall.HallNumber, hall.SeatCount, out int hallID))
            {
                hall.HallID = hallID;
                foreach (Seat seat in hall.Seats)
                    if (!SeatsModel.SaveSeat(hallID, seat.Row, seat.Place, seat.Type)) return false;
            }
            else return false;

            return TheatersModel.UpdateTheaterCapacity(hall.TheaterID, totalCapacity);
        }

        public static bool DeleteHall(int hallID)
        {
            return HallsModel.DeleteHall(hallID);
        }

        public static int FindNextHallNumber(long theaterID)
        {
            return HallsModel.FindNextHallNumber(theaterID);
        }
    }
}