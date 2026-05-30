using ColdCinema.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if already logged in
            }

            if (!IsPostBack)
            {
                LoadSettlements();
            }
        }

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            string selectedCity = Request.Form["settlementDropDown"].ToString();
            if (selectedCity == "NOT SELECTED") selectedCity = null;

            if (SignupController.RegisterUser(username, password, email, selectedCity))
            {
                // Automatically log in the user after successful registration
                Session["Username"] = username;
                Session["Email"] = email;
                Session["RoleID"] = 2;

                Session["UserID"] = SignupController.GetUserIDBySignature(email);


                Application.Lock();
                if (Application["totalOnline"] == null) Application["totalOnline"] = 0;
                Application["totalOnline"] = (int)Application["totalOnline"] + 1;
                Application.UnLock();

                Response.Redirect("HomePage.aspx"); // Redirect to homepage
            }
            else
            {
                // Handle registration failure (e.g., display an error message)
                errorMessage.Text = "Registration failed! This error could indicate this user already exists"; // Display an error message
                errorMessage.Visible = true; // Ensure the error message is visible
            }
        }

        public void LoadSettlements()
        {
            List<Settlement> settlements = XmlSettlementsParser.GetSettlementsFromXml();

            // Bind the settlements list to the Repeater control
            SettlementRepeater.DataSource = settlements;
            SettlementRepeater.DataBind();
        }
    }
}