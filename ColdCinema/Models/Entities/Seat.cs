using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Seat
    {
        public int SeatID { get; set; }  //fldSeatID 
        public long HallID { get; set; } //fldHallID 
        public int Row { get; set; }    // fldRow
        public int Place { get; set; } // fldPlace
        public int Type { get; set; } // fldType

        // Foreign key relationships
        public Hall Hall { get; set; } // Many-to-one with Hall
        public SeatType SeatType { get; set; } // One-to-One with tblSeatTypes



        public Seat() { }
        public Seat(int row, int place, int type, int? seatID = null)
        {
            if (seatID != null) this.SeatID = (int)seatID;

            this.Row = row;
            this.Place = place;
            this.Type = type;
        }


        public void LinkHall()
        {
            // this.Hall = HallsModel.GetHallByID(this.HallID);
        }

        public void LinkSeatType()
        {
            // this.SeatType = SeatsModel.GetSeatTypeByID(this.Type);
        }


    }
}