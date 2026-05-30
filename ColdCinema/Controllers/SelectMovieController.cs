using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class SelectMovieController
    {
        public static List<Screening> GetAllScreeningsOfTheater(long theaterID, DateTime start, DateTime end)
        {
            List<Screening> unsortedScreenings = new List<Screening>();
            List<Hall> halls = HallsModel.GetTheaterHalls(theaterID);
            foreach (Hall hall in halls)
                unsortedScreenings.AddRange(ScreeningsModel.GetScreeningsByHallID(hall.HallID));

            List<Screening> screenings = unsortedScreenings.Where(st => st.ScreeningTime >= start && st.ScreeningTime <= end).ToList();
            return screenings;
        }
    }
}