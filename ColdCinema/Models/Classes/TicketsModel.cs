using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class TicketsModel
    {
        public static List<Ticket> GetTicketsByScreeningID(long screeningID)
        {
            string query = "SELECT * FROM tblTickets WHERE fldScreeningID = @ScreeningID";
            var parameters = new Dictionary<string, object> { { "@ScreeningID", screeningID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<Ticket> tickets = new List<Ticket>();
            foreach (DataRow dr in dt.Rows)
            {
                long? userID = null;
                if (long.TryParse(dr["fldUserID"].ToString(), out long convertedUserID))
                    userID = convertedUserID;

                long? paymentMethodID = null;
                if (long.TryParse(dr["fldPaymentMethodID"].ToString(), out long convertedPaymentMethodID))
                    paymentMethodID = convertedPaymentMethodID;

                Ticket ticket = new Ticket(long.Parse(dr["fldScreeningID"].ToString()),
                    int.Parse(dr["fldSeatID"].ToString()), userID,
                    paymentMethodID, long.Parse(dr["fldTicketID"].ToString()),
                    DateTime.Parse(dr["fldPurchaseDate"].ToString()));

                tickets.Add(ticket);
            }

            return tickets;
        }

        public static bool InsertTicket(Ticket ticket)
        {
            string query = "INSERT INTO tblTickets (fldTicketID, fldUserID, fldScreeningID, fldSeatID, fldPaymentMethodID) VALUES (@TicketID, @UserID, @ScreeningID, @SeatID, @PaymentMethodID)";
            var parameters = new Dictionary<string, object>
            {
                { "@TicketID", ticket.TicketID },
                { "@UserID", ticket.UserID },
                { "@ScreeningID", ticket.ScreeningID },
                { "@SeatID", ticket.SeatID },
                { "@PaymentMethodID", ticket.PaymentMethodID }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

    }
}