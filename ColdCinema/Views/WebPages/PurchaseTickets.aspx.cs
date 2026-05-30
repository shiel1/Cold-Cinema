using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Net.Mail;
using System.Net;

namespace ColdCinema.Views.WebPages
{
	public partial class PurchaseTickets : System.Web.UI.Page
	{
        public List<long> ticketIDs = new List<long>();
        public Screening screening = new Screening();


        protected void Page_Load(object sender, EventArgs e)
		{
            if (Session["ScreeningID"] == null) Response.Redirect("SelectMovie.aspx");
            if (!PurchaseTicketsController.TryGetScreeningByScreeningID(long.Parse(Session["ScreeningID"].ToString()), out screening))
                Response.Redirect("SelectMovie.aspx");

            InitPageStatus();
            InitReceipt();
            InsertHallView();
            PaymentConfirmation.Style.Add("color", "#ff6fdc");
        }

        private void InsertHallView()
        {
            Hall hall = PurchaseTicketsController.GetHallByHallID(screening.HallID);
            List<Seat> takenSeats = PurchaseTicketsController.GetTakenSeatsByScreening(screening);

            string script = $"document.getElementById('hall-div').innerHTML += `{RenderHallToHtml(hall, takenSeats)}`;";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "AppendScript", script, true);
        }

        public static string RenderHallToHtml(Hall hall, List<Seat> takenSeats)
        {
            if (hall == null || hall.Seats == null || hall.Seats.Count == 0)
                return "<div id=\"main-seat-grid\"></div>";

            var takenSeatIDs = takenSeats.Select(s => s.SeatID);

            var seatGroups = hall.Seats
                .GroupBy(seat => seat.Row)
                .OrderBy(g => g.Key);

            StringBuilder sb = new StringBuilder();
            sb.Append("<div id=\"main-seat-grid\">");

            foreach (var rowGroup in seatGroups)
            {
                sb.Append("<div class=\"seat-row\">");

                var seatsInRow = rowGroup
                    .OrderBy(seat => seat.Place)
                    .ToList();

                foreach (var seat in seatsInRow)
                {
                    string cssClass = "";

                    switch (seat.Type)
                    {
                        case 0:
                            cssClass = "empty";
                            break;
                        case 1:
                            cssClass = "selected";
                            break;
                        case 2:
                            cssClass = "premium-selected";
                            break;
                        case 3:
                            cssClass = "special-selected";
                            break;
                        default:
                            cssClass = "unknown";
                            break;
                    }

                    if (takenSeatIDs.Contains(seat.SeatID))
                    {
                        cssClass += " takenSeat";
                    }

                    sb.Append($"<div class=\"seat {cssClass}\" data-row=\"{seat.Row}\" data-col=\"{seat.Place}\" data-seatid=\"{seat.SeatID}\"></div>");
                }

                sb.Append("</div>");
            }

            sb.Append("</div>");
            return sb.ToString();
        }

        private void InitReceipt()
        {
            movieTitleAndYear.Text = $"{screening.Movie.EntityName} ({screening.Movie.ReleaseDate.Substring(0, 4)})";
            theaterName.Text = screening.Hall.Theater.TheaterName;
            hallAndTime.Text = $"Hall {screening.Hall.HallNumber}, {screening.ScreeningTime:HH:mm}";
            paymentMethod.Text = "No Method Selected";
        }

        private void InitPageStatus()
        {
            QrSectionDiv.Visible = false;
            if (Session["UserID"] == null)
            {
                PaymentForm.Visible = true;
                LoggedUserPaymentForm.Visible = false;
            }
            else
            {
                PaymentForm.Visible = false;
                LoggedUserPaymentForm.Visible = true;
                BindPaymentMethods(long.Parse(Session["UserID"].ToString()));
            }
        }

        private void BindPaymentMethods(long userID)
        {
            rptPaymentMethods.DataSource = PurchaseTicketsController.GetPaymentMethodsByUserID(userID);
            rptPaymentMethods.DataBind();
        }

        private bool SimulateTransaction(long? paymentMethodID, Decimal totalPriceValue, out string message)
        {
            PaymentMethod method;

            if (paymentMethodID == null || paymentMethodID == -1)
            {
                string[] monthYear = Request.Form["ExpirationDate"].Split('/');
                if (monthYear == null || monthYear.Length != 2)
                {
                    message = "Invalid Expiration Date";
                    return false;
                }
                method = new PaymentMethod
                {
                    CardNumber = Request.Form["CardNumber"],
                    CardType = PaymentProcessor.GetCardType(Request.Form["CardNumber"]),
                    ExpiryMonth = int.Parse(monthYear[0]),
                    ExpiryYear = int.Parse(monthYear[1]),
                    CardHolderName = Request.Form["HolderName"]
                };
            }
            else method = PurchaseTicketsController.GetPaymentMethodByID((long)paymentMethodID);

            PaymentProcessor processor = new PaymentProcessor();
            var result = processor.ProcessPayment(method, totalPriceValue);
            message = result.Message;
            return result.Success;
        }

        protected void CheckoutBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedSeatsAsJson.Value)) return;

            long? paymentMethodID = null;
            long? userID = (long?)Session["UserID"];
            if (userID != null)
            {
                string selectedID = hfSelectedMethodID.Value;
                if (string.IsNullOrEmpty(selectedID) || !PurchaseTicketsController.CheckMethodID(long.Parse(selectedID)))
                {
                    StatusLabel.Text = "Select a valid payment method!";
                    return;
                }
                paymentMethodID = long.Parse(selectedID);
                PaymentMethod method = PurchaseTicketsController.GetPaymentMethodByID((long)paymentMethodID);
                paymentMethod.Text = selectedID + " - " + method.CardType;
                cardLastDigits.Text = "**** " + method.CardNumber.Substring(method.CardNumber.Length - 4);
            }

            int[] selectedSeatsIDs = JsonSerializer.Deserialize<string[]>(selectedSeatsAsJson.Value).Select(int.Parse).ToArray();
            
            long screeningID = screening.ScreeningID;  

            List<Ticket> tickets = new List<Ticket>();
            foreach (int seatID in selectedSeatsIDs)
                tickets.Add(new Ticket(screeningID, seatID, userID, paymentMethodID));

            if (!Decimal.TryParse(totalPriceHiddenField.Value, out Decimal totalPriceValue))
                return;
            
            if (!SimulateTransaction(paymentMethodID, totalPriceValue, out string transactionMessage))
            {
                PaymentConfirmation.Text = $"Failed To Confirm Transactions! Error: {transactionMessage}";
                return;
            }

            if (PurchaseTicketsController.InsertTickets(tickets))
            {
                PaymentConfirmation.Style.Add("color", "#30a3ff");
                PaymentConfirmation.Text = transactionMessage + " - Successfully Purchased Tickets!";
                ticketIDs = tickets.Select(id => id.TicketID).ToList();
                InsertTicketsQR();
                if (userID != null)
                    SendEmail(Session["Email"].ToString(), tickets);

                PaymentForm.Visible = false;
                LoggedUserPaymentForm.Visible = false;
                CheckoutBtn.Visible = false;

                InsertHallView();
            }
            else
            {
                PaymentConfirmation.Text = "Failed To Verify Seats!";
            }
        }

        private void InsertTicketsQR()
        {
            List<QrHandler> qrList = ticketIDs.Select(n => new QrHandler
            {
                QrCodeBase64 = QrHandler.GenerateQrCodeBase64(n)
            }).ToList();

            Repeater1.DataSource = qrList;
            Repeater1.DataBind();

            QrSectionDiv.Visible = true;
        }



        public string messageText = @"
            Hello,

            Thank you for purchasing your tickets with Cold Cinema Website!
            Attached to this email, you will find your digital tickets in the form of QR code images. Each QR must be presented at the entrance of the theater, either printed or directly from your mobile device.
            Please make sure to arrive at least 15 minutes before the screening time to allow for seating and verification. Our staff will scan the QR codes upon entry to validate your access.
            We appreciate your support and hope you enjoy the show!

            Best regards,
            Cold Cinema Team
        ";

        public string coldCinemaEmail = "ColdCinemaIsrael@gmail.com", coldCinemaAppPassword = "pkbucjxsihjpeciw";

        private void SendEmail(string recipientEmail, List<Ticket> tickets)
        {
            try
            {
                string ticketCodes = string.Join(Environment.NewLine, tickets.Select(t => t.TicketID));
                string emailBody = $"{messageText}\n\nMovie: {screening.Movie.EntityName} ({screening.Movie.ReleaseDate.Substring(0, 4)})\nTheater: {screening.Hall.Theater.TheaterName}\nHall: {screening.Hall.HallNumber}\nDate & Time: {screening.ScreeningTime:dd/MM HH:mm}\n\nTicket IDs:\n{ticketCodes}";

                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(coldCinemaEmail),
                    Subject = "Cold Cinema: "+ tickets.Count + " Tickets",
                    Body = emailBody,
                    IsBodyHtml = false
                };

                mailMessage.To.Add(recipientEmail);

                // Generate and attach QR images
                var qrGenerator = new QRCodeGenerator();
                foreach (var ticket in tickets)
                {
                    using (var qrCodeData = qrGenerator.CreateQrCode(ticket.TicketID.ToString(), QRCodeGenerator.ECCLevel.Q))
                    {
                        var qrCode = new QRCode(qrCodeData);
                        using (Bitmap bitmap = qrCode.GetGraphic(20))
                        {
                            var attachmentStream = new MemoryStream();
                            bitmap.Save(attachmentStream, ImageFormat.Png);
                            attachmentStream.Position = 0;

                            Attachment attachment = new Attachment(attachmentStream, $"Ticket_{ticket.TicketID}.png", "image/png");
                            mailMessage.Attachments.Add(attachment);
                            // Don't dispose attachmentStream — it must stay alive until mail is sent
                        }
                    }
                }

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(coldCinemaEmail, coldCinemaAppPassword),
                    EnableSsl = true
                };

                smtpClient.Send(mailMessage);

                PaymentConfirmation.Text += " (sent mail)";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                PaymentConfirmation.Text += " (Error sending mail)";
            }
        }
    }

    public class QrHandler
    {
        public static string GenerateQrCodeBase64(long number)
        {
            using (var qrGenerator = new QRCodeGenerator())
            using (var qrCodeData = qrGenerator.CreateQrCode(number.ToString(), QRCodeGenerator.ECCLevel.Q))
            using (var qrCode = new QRCode(qrCodeData))
            using (var bitmap = qrCode.GetGraphic(20))
            using (var ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Png);
                var base64 = Convert.ToBase64String(ms.ToArray());
                return $"data:image/png;base64,{base64}";
            }
        }

        public string QrCodeBase64 { get; set; }
    }
}