using AngleSharp.Dom;
using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using Ganss.Xss;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class EditTheater : System.Web.UI.Page
    {
        private class HallHTML
        {
            public Hall Hall { get; set; }
            public string SeatGridHtml { get; set; }

            public HallHTML(Hall hall, string hallHtmlCode)
            {
                Hall = hall;
                SeatGridHtml = hallHtmlCode;
            }
        }


        public Theater theater;
        public long theaterID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int.Parse(Session["RoleID"].ToString()) != 6 && int.Parse(Session["RoleID"].ToString()) != 5))
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            if (int.Parse(Session["RoleID"].ToString()) == 5)
            {
                long? currentId = ManageTheatersController.GetTheaterIDByManager(long.Parse(Session["UserID"].ToString()));
                if (currentId != null)
                    theaterID = (long)currentId;
                else Response.Redirect("RequestSupport.aspx");
            }
            else long.TryParse(Session["TheaterToEdit"]?.ToString(), out theaterID);

            if (theaterID == 0)
                Response.Redirect("ManageTheaters.aspx");

            theater = ManageTheatersController.GetTheaterByID(theaterID);
            if (!IsPostBack)
            {
                if (theater != null)
                {
                    // fill editable fields
                    TheaterNameTextBox.Text = theater.TheaterName;
                    LoadBureaus();
                    TheaterPhotoImg.ImageUrl = theater.TheaterPhoto;
                    LoadHalls();
                }
            }
        }

        public void LoadBureaus()
        {
            List<Settlement> bureaus = XmlSettlementsParser.GetSettlementsFromXml("napa");

            // Bind the bureaus list to the Repeater control
            LocationDropDown.DataSource = bureaus.Select(b => b.DistrictName);
            LocationDropDown.DataBind();

            if (bureaus.Select(b => b.DistrictName).Contains(theater.Location))
                LocationDropDown.SelectedValue = theater.Location;
        }

        public void LoadHalls()
        {
            List<HallHTML> hallHTMLs = new List<HallHTML>();
            foreach (Hall hall in theater.Halls)
            {
                hallHTMLs.Add(new HallHTML(hall, GenerateHallHtml(hall)));
            }
            HallsRepeater.DataSource = hallHTMLs;
            HallsRepeater.DataBind();

        }

        protected void ValidatePhotoUpload(object source, ServerValidateEventArgs args)
        {
            if (TheaterPhotoUpload.HasFile)
            {
                string ext = Path.GetExtension(TheaterPhotoUpload.FileName).ToLower();
                args.IsValid = (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif");
            }
            else
            {
                // if no new file uploaded, validation passes (photo remains unchanged)
                args.IsValid = true;
            }
        }

        protected void UpdateTheater_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // retrieve updated values
                string newName = TheaterNameTextBox.Text.Trim();
                string newLocation = LocationDropDown.SelectedValue;
                string newPhotoPath = TheaterPhotoImg.ImageUrl; // keep existing photo by default

                if (TheaterPhotoUpload.HasFile)
                {
                    string ext = Path.GetExtension(TheaterPhotoUpload.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
                    {
                        string folderPath = Server.MapPath("~/Views/Images/ClientSavedContent/");
                        if (!Directory.Exists(folderPath))
                            Directory.CreateDirectory(folderPath);
                        string fileName = Path.GetFileName(TheaterPhotoUpload.FileName);
                        string savePath = Path.Combine(folderPath, fileName);
                        TheaterPhotoUpload.SaveAs(savePath);
                        newPhotoPath = "/Views/Images/ClientSavedContent/" + fileName;
                    }
                }

                if (ManageTheatersController.UpdateTheater(theaterID, newName, newLocation, newPhotoPath))
                    StatusLabel.Text = "Theater updated successfully.";
                else StatusLabel.Text = "Failed to update theater!";
            }
        }

        public static string GenerateHallHtml(Hall hall)
        {
            // use hall.HallNumber to create a unique id for the outer container
            var sb = new StringBuilder();
            sb.AppendFormat("<div class=\"seat-grid-class\" id=\"seat-grid-{0}\">", hall.HallNumber);

            // Group seats by their row value, ordering rows and then seats by column.
            var rows = hall.Seats.GroupBy(seat => seat.Row)
                                 .OrderBy(g => g.Key);
            foreach (var rowGroup in rows)
            {
                sb.Append("<div class=\"seat-row\">");
                foreach (var seat in rowGroup.OrderBy(s => s.Place))
                {
                    // The seat div includes its state class and data attributes for row and column.
                    sb.AppendFormat("<div class=\"seat {0}\" data-row=\"{1}\" data-col=\"{2}\"></div>",
                        ConvertTypeToString(seat.Type), seat.Row, seat.Place);
                }
                sb.Append("</div>");
            }

            sb.Append("</div>");
            return sb.ToString();
        }

        private static string ConvertTypeToString(int type)
        {
            if (type == 0) return "empty";
            if (type == 1) return "selected";
            if (type == 2) return "premium-selected";
            if (type == 3) return "special-selected";
            return "empty";
        }

        protected void DeleteHall_Command(object sender, CommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int hallID)) return;
            if (ManageTheatersController.DeleteHall(hallID))
            {
                theater = ManageTheatersController.GetTheaterByID(theaterID);
                LoadHalls();
            }
            else StatusLabel.Text = "Failed to delete hall!";
        }

        protected void AddHall_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                int totalCapacity = theater.TotalCapacity;

                HtmlSanitizer sanitizer = new HtmlSanitizer();
                string sanitizedHtml = sanitizer.Sanitize(Request.Form["seatGridHtml-0"]);

                if (sanitizedHtml != null)
                {
                    string seatGridHtml = Request.Form["seatGridHtml-0"];

                    int hallNumber = ManageTheatersController.FindNextHallNumber(theaterID);

                    Hall hall = ParseSeatGrid(seatGridHtml, theater.TheaterID , hallNumber);
                    if (hall == null) return;
                    totalCapacity += hall.SeatCount;

                    if (ManageTheatersController.UpdateTheaterHalls(hall, totalCapacity))
                    {
                        theater = ManageTheatersController.GetTheaterByID(theaterID);
                        LoadHalls();
                    }
                    else StatusLabel.Text = "Failed to add hall!";
                }
                else StatusLabel.Text = "Hall was not in the correct format!";
            }
        }

        //add validation to make sure its a grid and no html has been altered and also update only if js conditions are met! 
        public static Hall ParseSeatGrid(string html, long theaterID, int hallNumber)
        {
            if (string.IsNullOrEmpty(html)) return null;

            // Load the HTML using HtmlAgilityPack
            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);

            // Initialize the Hall object
            Hall hall = new Hall(theaterID, hallNumber, 0);

            // Find all seat elements excluding seat-row divs
            var seatNodes = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'seat') and not(contains(@class, 'seat-row'))]");
            if (seatNodes == null)
                return hall;

            // Iterate through all seat nodes and create the corresponding Seat objects
            foreach (var seatNode in seatNodes)
            {
                // Extract row, column, and seat type
                int row = int.Parse(seatNode.GetAttributeValue("data-row", "-1")) + 1;
                int col = int.Parse(seatNode.GetAttributeValue("data-col", "-1")) + 1;
                string seatClass = seatNode.GetAttributeValue("class", "");

                // Create a Seat object and set its properties
                Seat seat = new Seat(row, col, GetSeatType(seatClass));

                // Add the seat to the hall
                hall.AddSeat(seat);
            }

            return hall;
        }

        private static int GetSeatType(string seatClass)
        {
            if (seatClass.Contains("premium-selected")) return 2; // Premium seat
            if (seatClass.Contains("special-selected")) return 3; // Special seat
            if (seatClass.Contains("selected")) return 1; // Regular seat
            if (seatClass.Contains("empty")) return 0; // Empty seat

            return 0;
        }
    }
}