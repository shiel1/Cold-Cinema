using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class EditAccount : System.Web.UI.Page
    {
        public string cityValue = "", citySelected = "", defaultSelected = "selected='selected'";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in

            errorMessage.Visible = false;

            if (!IsPostBack)
            {
                LoadSettlements();
                LoadUserInfo(); // Load user info on page load
            }
        }

        public void LoadSettlements()
        {
            List<Settlement> settlements = XmlSettlementsParser.GetSettlementsFromXml();

            // Bind the settlements list to the Repeater control
            SettlementRepeater.DataSource = settlements;
            SettlementRepeater.DataBind();
        }

        private void LoadUserInfo()
        {
            // Get the user's information
            long userID = long.Parse(Session["UserID"].ToString());
            User user = EditAccountController.GetUserInfo(userID);

            // Fill text fields with user data
            UsernameLabel.Text = user.Username;
            UsernameTextBox.Text = user.Username;
            PasswordLabel.Text = user.Password;
            //PasswordTextBox.TextMode = TextBoxMode.SingleLine;
            PasswordTextBox.Text = user.Password;



            EmailLabel.Text = user.Email;
            EmailTextBox.Text = user.Email;


            CurrentSettlementLabel.Text = GetUserLocation(user.City);

            if (user.City != null)
            {
                cityValue = user.City;
                citySelected = "selected='selected'";
                defaultSelected = "";
            }

            RoleNameLabel.Text = user.Role.Name;
            RoleDescriptionLabel.Text = user.Role.Description;
        }

        public string GetUserLocation(string city)
        {
            if (city.LastIndexOf('=') > 0)
                return city.Substring(0, city.LastIndexOf('=') - 1);
            else
                return city;
        }

        protected void SaveChanges_Click(object sender, EventArgs e)
        {
            long userID = long.Parse(Session["UserID"].ToString());
            string newUsername = UsernameTextBox.Text;
            string newPassword = PasswordTextBox.Text;
            string newEmail = EmailTextBox.Text;
            string newSettlement = Request.Form["settlementDropdown"];

            if (newUsername == "") newUsername = UsernameLabel.Text;
            if (newPassword == "") newPassword = PasswordLabel.Text;
            if (newEmail == "") newEmail = EmailLabel.Text;

            if (EditAccountController.UpdateAccount(userID, newUsername, newPassword, newEmail, newSettlement, int.Parse(Session["RoleID"].ToString())))
            {
                User user = EditAccountController.GetUserInfo(userID);

                // If the update is successful, reload the page with new info
                Session["Username"] = user.Username;
                Session["Email"] = user.Email;
                Session["RoleID"] = user.RoleID;

                Response.Redirect("EditAccount.aspx");
            }
            else
            {
                // Handle the error (e.g., display a message)
                errorMessage.Text = "Failed to update account information.";
                errorMessage.Visible = true; // Ensure the error message is visible
            }
        }

        protected void DeleteUser_Click(object sender, EventArgs e)
        {
            long userID = long.Parse(Session["UserID"].ToString());
            if (EditAccountController.DeleteAccount(userID))
            {
                Session.Clear();

                Application.Lock();
                if (Application["totalOnline"] != null)
                    Application["totalOnline"] = (int)Application["totalOnline"] - 1;
                Application.UnLock();

                Response.Redirect("HomePage.aspx");
            }
            else
            {
                // Handle the error (e.g., display a message)
                errorMessage.Text = $"Failed to delete your account!";
                errorMessage.Visible = true;
            }
        }
    }
}