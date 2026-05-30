using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Ticket
    {
        public long TicketID { get; set; }              //fldTicketID
        public long? UserID { get; set; }               // fldUserID
        public long ScreeningID { get; set; }         // fldScreeningID
        public int SeatID { get; set; }             // fldSeatID
        public long? PaymentMethodID { get; set; }   //fldPaymentMethodID
        public DateTime PurchaseDate { get; set; } // fldPurchaseDate

        // Foreign key relationships
        public User User { get; set; } // Many-to-one with User
        public Screening Screening { get; set; } // Many-to-one with Screening
        public Seat Seat { get; set; } // Many-to-one with Seat
        public PaymentMethod PaymentMethod { get; set; } // Many-to-one with Payment


        public Ticket() { }
        public Ticket(long screeningID, int seatID, long? userID = null, long? paymentMethodID = null, long? ticketID = null, DateTime? purchaseDate = null)
        {
            if (ticketID == null) this.TicketID = Models.Classes.MainModel.GetRandomID("tblTickets", "fldTicketID");
            else this.TicketID = (long)ticketID;
            this.UserID = userID;
            this.ScreeningID = screeningID;
            this.SeatID = seatID;
            this.PaymentMethodID = paymentMethodID;

            if (purchaseDate == null) this.PurchaseDate = DateTime.Now;
            else this.PurchaseDate = (DateTime)purchaseDate;
        }


        public void LinkUser()
        {
            if (this.User == null) return;
            this.User = UsersModel.GetUserByUserID((long)this.UserID);
        }
        public void LinkScreening()
        {
            this.Screening = ScreeningsModel.GetScreeningByScreeningID(this.ScreeningID);
        }
        public void LinkSeat()
        {

        }
        public void LinkPaymentMethod()
        {

        }
    }
}