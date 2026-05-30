using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using Ganss.Xss;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class NewTheater : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || int.Parse(Session["RoleID"].ToString()) != 6)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            if (!IsPostBack)
            {
                LoadBureaus();
            }
        }

        public void LoadBureaus()
        {
            List<Settlement> bureaus = XmlSettlementsParser.GetSettlementsFromXml("napa");

            // Bind the bureaus list to the Repeater control
            SettlementRepeater.DataSource = bureaus;
            SettlementRepeater.DataBind();
        }

        protected void SearchUsers_Click(object sender, EventArgs e)
        {
            string searchQuery = NewTheaterManagerTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                // Filter movies based on the search query
                var filteredUsers = ManageTheatersController.GetAllUsers().Where(m => (m.Username + m.Email + m.UserID).ToLower().Contains(searchQuery)).ToList();

                // Bind the filtered list to the Repeater
                LoadUsersSearchResults(filteredUsers);
            }
            else
            {
                LoadUsersSearchResults(null);
            }
        }

        private void LoadUsersSearchResults(List<User> users)
        {
            SearchResultsRepeater.DataSource = users;
            SearchResultsRepeater.DataBind();
        }

        protected void SelectNewUser_Command(object sender, CommandEventArgs e)
        {
            // expected format: "new@UserID_Username_Email"
            string commandArg = e.CommandArgument.ToString();
            if (commandArg.StartsWith("new@"))
            {
                string data = commandArg.Substring(4);
                string[] parts = data.Split('_');
                if (parts.Length >= 3)
                {
                    SelectedUserId.Value = parts[0]; // store the user id
                    newSelectedUser.InnerText = "selected: " + parts[1] + " (" + parts[2] + ")";
                }
            }
        }

        protected void ValidateFileUpload(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            if (NewTheaterPhotoUpload.HasFile)
            {
                string ext = Path.GetExtension(NewTheaterPhotoUpload.FileName).ToLower();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
                    args.IsValid = true;
                else args.IsValid = false;
            }
            else
            {
                // adjust this if a photo is required or optional
                args.IsValid = true;
            }
        }

        protected void AddTheater_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // theater name from textbox
                string theaterName = NewTheaterNameTextBox.Text.Trim();
                // selected location from dropdown
                string location = Request.Form["settlementDropDown"];

                // handle file upload and validate image extension
                string photoPath = "/Views/Images/SourceLibrary/defaultLocation.jpg";
                if (NewTheaterPhotoUpload.HasFile)
                {
                    string ext = Path.GetExtension(NewTheaterPhotoUpload.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
                    {
                        string folderPath = Server.MapPath("~/Views/Images/ClientSavedContent/");
                        if (!Directory.Exists(folderPath))
                            Directory.CreateDirectory(folderPath);
                        string fileName = Path.GetFileName(NewTheaterPhotoUpload.FileName);
                        string savePath = Path.Combine(folderPath, fileName);
                        NewTheaterPhotoUpload.SaveAs(savePath);
                        photoPath = "/Views/Images/ClientSavedContent/" + fileName;
                    }
                    else
                    {
                        StatusLabel.Text = "invalid image file.";
                        return;
                    }
                }

                // get theater manager id from hidden field
                if(!long.TryParse(SelectedUserId.Value, out long managerId))
                {
                    StatusLabel.Text = "Manager is required!";
                    return;
                }

                // parse hall count
                int.TryParse(hallsCount.Value, out int hallCount);


                // create the theater object (db insertion handled separately)
                Theater newTheater = new Theater
                (
                    theaterName,
                    location,
                    managerId,
                    photoPath,
                    hallCount
                );

                int totalCapacity = 0;

                List<Hall> halls = new List<Hall>();
                for (int i = 0; i < hallCount; i++)
                {
                    string hiddenFieldId = "seatGridHtml-" + i;

                    HtmlSanitizer sanitizer = new HtmlSanitizer();
                    string sanitizedHtml = sanitizer.Sanitize(Request.Form[hiddenFieldId]);

                    if (sanitizedHtml != null)
                    {
                        string seatGridHtml = Request.Form[hiddenFieldId];
                        Hall hall = ParseSeatGrid(seatGridHtml, newTheater.TheaterID, i + 1);
                        if (hall != null)
                        {
                            halls.Add(hall);
                            totalCapacity += hall.SeatCount;
                        }
                    }
                }

                newTheater.TotalCapacity = totalCapacity;

                if (ManageTheatersController.InsertTheater(newTheater) && ManageTheatersController.InsertHalls(halls))
                {
                    // now pass newTheater to your business logic or data layer
                    StatusLabel.Text = "New theater created: " + newTheater.TheaterName;
                }
                else StatusLabel.Text = "Faild to create new theater!";

            }
        }
 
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