using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class PurchaseTicketsController
    {
        public static bool TryGetScreeningByScreeningID(long screeningID, out Screening screening)
        {
            screening = ScreeningsModel.GetScreeningByScreeningID(screeningID);
            return screening != null;
        }

        public static Hall GetHallByHallID(int hallID)
        {
            return HallsModel.GetHallByHallID(hallID);
        }

        public static List<Seat> GetTakenSeatsByScreening(Screening screening)
        {
            List<Ticket> tickets = TicketsModel.GetTicketsByScreeningID(screening.ScreeningID);
            List<int> seatIDs = tickets.Select(s => s.SeatID).ToList();

            return GetTakenSeatsInHall(screening.HallID, seatIDs);
        }

        public static List<Seat> GetTakenSeatsInHall(int hallID, List<int> seatIDs)
        {
            List<Seat> hallSeats = SeatsModel.GetHallSeats(hallID);
            return hallSeats.Where(si => seatIDs.Contains(si.SeatID)).ToList();
        }

        public static bool InsertTickets(List<Ticket> tickets)
        {
            foreach (Ticket ticket in tickets)
                if (!SeatsModel.SeatIsExist(ticket.SeatID)) return false;

            foreach (Ticket ticket in tickets)
                if (!TicketsModel.InsertTicket(ticket)) return false;

            return true;
        }

        public static List<PaymentMethod> GetPaymentMethodsByUserID(long userID)
        {
            return PaymentMethodsModel.GetPaymentMethodsByUserID(userID);
        }

        public static bool CheckMethodID(long methodID)
        {
            return PaymentMethodsModel.PaymentMethodIsExist(methodID);
        }

        public static PaymentMethod GetPaymentMethodByID(long methodID)
        {
            return PaymentMethodsModel.GetPaymentMethodByID(methodID);
        }
    }
}