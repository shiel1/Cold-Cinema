using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Hall
    {
        public int HallID { get; set; }       //fldHallID 
        public long TheaterID { get; set; }   // fldTheaterID
        public int HallNumber { get; set; }  // fldHallNumber
        public int SeatCount { get; set; }  // fldSeatCount

        // Foreign key relationships
        public Theater Theater { get; set; } // Many-to-one with Theater

        // One-to-many relationships
        public List<Seat> Seats { get; set; } // One-to-many with tblSeats



        public Hall() { }
        public Hall(long theaterID, int hallNumber, int seatCount = 0, int? hallID = null)
        {
            if (hallID != null) this.HallID = (int)hallID;

            this.TheaterID = theaterID;
            this.HallNumber = hallNumber;
            this.SeatCount = seatCount;

            // Initialize list
            this.Seats = new List<Seat>();
        }

        public void AddSeat(Seat seat)
        {
            this.Seats.Add(seat);
            this.SeatCount++;
        }
        public void LinkTheater()
        {
            this.Theater = TheatersModel.GetTheaterByID(this.TheaterID);
        }
        public void LinkSeats()
        {
            this.Seats = SeatsModel.GetHallSeats(this.HallID);
        }
    }
}