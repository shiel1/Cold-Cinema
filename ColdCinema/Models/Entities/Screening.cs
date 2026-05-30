using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Screening
    {
        public long ScreeningID { get; set; }          // fldScreeningID
        public int MovieID { get; set; }              // fldMovieID
        public int HallID { get; set; }             // fldHallID
        public DateTime ScreeningTime { get; set; } // fldScreeningTime
        public int Length { get; set; }            // fldLength
        public decimal Price { get; set; }        // fldPrice

        // Foreign key relationships
        public Movie Movie { get; set; } // Many-to-one with DiscoverMovie
        public Hall Hall { get; set; }  // Many-to-one with Hall

        // One-to-many relationships
        List<Ticket> Tickets { get; set; } // List of tickets for the screening



        public Screening() { }
        public Screening(int movieID, int hallID, DateTime screeningTime, int length, decimal price, long? screeningID = null)
        {
            if (screeningID == null) this.ScreeningID = MainModel.GetRandomID("tblScreenings", "fldScreeningID");
            else this.ScreeningID = (long)screeningID;

            MovieID = movieID;
            HallID = hallID;
            ScreeningTime = screeningTime;
            Length = length;
            Price = price;

            this.Tickets = new List<Ticket>();
        }



        public void LinkMovie()
        {
            this.Movie = MoviesModel.GetMovieByMovieID(this.MovieID);
        }
        public void LinkHall()
        {
            this.Hall = HallsModel.GetHallByHallID(this.HallID);
        }
        public void AddTicket(Ticket ticket)
        {
            if (!Tickets.Contains(ticket))
            {
                Tickets.Add(ticket);
            }
        }
    }
}